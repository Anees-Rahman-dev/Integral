using Integral.IdentityService.Application.DTOs;
using Integral.IdentityService.Application.Exceptions;
using Integral.IdentityService.Application.Interfaces;
using Integral.IdentityService.Application.Settings;
using Integral.IdentityService.Domain.Entities;
using Integral.IdentityService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Data;
using static System.Net.Mime.MediaTypeNames;

namespace Integral.IdentityService.Infrastructure.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IdentityAuthenticationDbContext _context;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IRefreshTokenService _refreshTokenService;
        private readonly JwtSettings _jwtSettings;

        public AuthenticationService(
            IdentityAuthenticationDbContext context,
            IPasswordHasher passwordHasher,
            IJwtTokenService jwtTokenService,
            IRefreshTokenService refreshTokenService,
            IOptions<JwtSettings> jwtOptions)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _jwtTokenService = jwtTokenService;
            _refreshTokenService = refreshTokenService;
            _jwtSettings = jwtOptions.Value;
        }

        public async Task<LoginResponse> LoginAsync(
            LoginRequest request,
            CancellationToken cancellationToken = default)
        {
            var slug = request.Slug.Trim().ToLowerInvariant();
            var email = request.Email.Trim().ToLowerInvariant();

            // Find the organization.
            var tenant = await _context.Tenants
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    t => t.Slug == slug && t.IsActive,
                    cancellationToken);

            if (tenant is null)
            {
                throw new InvalidCredentialsException();
            }

            // Find the user within the organization.
            var user = await _context.Users
                .AsNoTracking()
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
                .SingleOrDefaultAsync(
                    u => u.TenantId == tenant.Id
                        && u.Email == email
                        && u.IsActive,
                    cancellationToken);

            if (user is null)
            {
                throw new InvalidCredentialsException();
            }

            // Verify the password.
            if (!_passwordHasher.VerifyPassword(
                    user, request.Password))
            {
                throw new InvalidCredentialsException();
            }

            // Retrieve assigned roles.
            var roles = user.UserRoles
                .Select(ur => ur.Role.Name)
                .Distinct()
                .ToList();

            // Retrieve assigned permissions.
            var permissions = user.UserRoles
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.Permission.Code)
                .Distinct()
                .ToList();

            // Generate JWT access token.
            var (token, expiresAtUtc) =
                _jwtTokenService.GenerateAccessToken(
                    user, roles, permissions);
             
            // Create a new login session.
            var now = DateTime.UtcNow;
            var sessionId = Guid.NewGuid();

            // Generate and hash the refresh token.
            var refreshToken =
                _refreshTokenService.GenerateToken();

            var refreshTokenHash =
                _refreshTokenService.HashToken(refreshToken);

            // Calculate expiration times.
            var sessionExpiresAtUtc = now.AddDays(
                _jwtSettings.SessionExpirationDays);

            var refreshTokenExpiresAtUtc = now.AddDays(
                _jwtSettings.RefreshTokenExpirationDays);

            // Refresh token must not outlive the session.
            if (refreshTokenExpiresAtUtc > sessionExpiresAtUtc)
            {
                refreshTokenExpiresAtUtc = sessionExpiresAtUtc;
            }

            // Create the database record.
            var refreshTokenEntity = new RefreshToken
            {
                Id = Guid.NewGuid(),
                TenantId = tenant.Id,
                UserId = user.Id,
                SessionId = sessionId,
                TokenHash = refreshTokenHash,
                ExpiresAtUtc = refreshTokenExpiresAtUtc,
                SessionExpiresAtUtc = sessionExpiresAtUtc,
                CreatedAtUtc = now
            };

            // Persist the refresh token hash.
            _context.Set<RefreshToken>().Add(refreshTokenEntity);

            await _context.SaveChangesAsync(cancellationToken);

            // Return authentication and session information.
            return new LoginResponse
            {
                UserId = user.Id,
                TenantId = tenant.Id,
                FullName = user.FullName,
                Email = user.Email,
                OrganizationName = tenant.Name,
                AccessToken = token,
                ExpiresAtUtc = expiresAtUtc,
                RefreshToken = refreshToken,
                RefreshTokenExpiresAtUtc = refreshTokenExpiresAtUtc,
                SessionId = sessionId,
                SessionExpiresAtUtc = sessionExpiresAtUtc,
                Roles = roles,
                Permissions = permissions
            };
        }

        public async Task<LoginResponse> RefreshAsync(
    RefreshTokenRequest request,
    CancellationToken cancellationToken = default)
        {
            // Hash the received refresh token.
            var tokenHash =
                _refreshTokenService.HashToken(request.RefreshToken);

            // Identify the session.
            var tokenInfo = await _context.RefreshTokens
                .AsNoTracking()
                .Where(x => x.TokenHash == tokenHash)
                .Select(x => new
                {
                    x.TenantId,
                    x.UserId,
                    x.SessionId
                })
                .SingleOrDefaultAsync(cancellationToken);

            if (tokenInfo is null)
            {
                throw new InvalidRefreshTokenException();
            }

            // Begin a database transaction.
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.ReadCommitted,
                    cancellationToken);

            // Prevent concurrent operations on the same session.
            await LockSessionAsync(
                tokenInfo.SessionId,
                cancellationToken);

            // Reload the token after acquiring the lock.
            var existingToken = await _context.RefreshTokens
                .SingleOrDefaultAsync(
                    x => x.TokenHash == tokenHash &&
                         x.TenantId == tokenInfo.TenantId &&
                         x.UserId == tokenInfo.UserId &&
                         x.SessionId == tokenInfo.SessionId,
                    cancellationToken);

            if (existingToken is null)
            {
                throw new InvalidRefreshTokenException();
            }

            var now = DateTime.UtcNow;

            // Detect reuse of an already rotated token.
            if (existingToken.IsRevoked)
            {
                if (existingToken.ReplacedByTokenHash is not null)
                {
                    await RevokeSessionAsync(
                        existingToken.TenantId,
                        existingToken.UserId,
                        existingToken.SessionId,
                        "Refresh token reuse detected",
                        now,
                        cancellationToken);

                    await transaction.CommitAsync(cancellationToken);
                }

                throw new InvalidRefreshTokenException();
            }

            // Reject expired refresh tokens or sessions.
            if (existingToken.IsExpired)
            {
                throw new InvalidRefreshTokenException();
            }

            // Verify that the organization is still active.
            var tenant = await _context.Tenants
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    t => t.Id == existingToken.TenantId &&
                         t.IsActive,
                    cancellationToken);

            if (tenant is null)
            {
                throw new InvalidRefreshTokenException();
            }

            // Retrieve the active user and current permissions.
            var user = await _context.Users
                .AsNoTracking()
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
                .SingleOrDefaultAsync(
                    u => u.Id == existingToken.UserId &&
                         u.TenantId == existingToken.TenantId &&
                         u.IsActive,
                    cancellationToken);

            if (user is null)
            {
                throw new InvalidRefreshTokenException();
            }

            // Retrieve current roles.
            var roles = user.UserRoles
                .Select(ur => ur.Role.Name)
                .Distinct()
                .ToList();

            // Retrieve current permissions.
            var permissions = user.UserRoles
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.Permission.Code)
                .Distinct()
                .ToList();

            // Generate the replacement refresh token.
            var newRefreshToken =
                _refreshTokenService.GenerateToken();

            var newRefreshTokenHash =
                _refreshTokenService.HashToken(newRefreshToken);

            var refreshTokenExpiresAtUtc = now.AddDays(
                _jwtSettings.RefreshTokenExpirationDays);

            // The replacement token must not outlive the session.
            if (refreshTokenExpiresAtUtc >
                existingToken.SessionExpiresAtUtc)
            {
                refreshTokenExpiresAtUtc =
                    existingToken.SessionExpiresAtUtc;
            }

            // Revoke the old refresh token.
            existingToken.RevokedAtUtc = now;
            existingToken.UpdatedAtUtc = now;
            existingToken.RevocationReason = "Token rotated";
            existingToken.ReplacedByTokenHash = newRefreshTokenHash;

            // Create the replacement token record.
            var replacementToken = new RefreshToken
            {
                Id = Guid.NewGuid(),
                TenantId = existingToken.TenantId,
                UserId = existingToken.UserId,
                SessionId = existingToken.SessionId,
                TokenHash = newRefreshTokenHash,
                ExpiresAtUtc = refreshTokenExpiresAtUtc,
                SessionExpiresAtUtc =
                    existingToken.SessionExpiresAtUtc,
                CreatedAtUtc = now
            };

            _context.RefreshTokens.Add(replacementToken);

            // Generate a new JWT access token.
            var (accessToken, expiresAtUtc) =
                _jwtTokenService.GenerateAccessToken(
                    user, roles, permissions);

            // Persist rotation atomically.
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            // Return the updated authentication information.
            return new LoginResponse
            {
                UserId = user.Id,
                TenantId = tenant.Id,
                FullName = user.FullName,
                Email = user.Email,
                OrganizationName = tenant.Name,
                AccessToken = accessToken,
                ExpiresAtUtc = expiresAtUtc,
                RefreshToken = newRefreshToken,
                RefreshTokenExpiresAtUtc =
                    refreshTokenExpiresAtUtc,
                SessionId = existingToken.SessionId,
                SessionExpiresAtUtc =
                    existingToken.SessionExpiresAtUtc,
                Roles = roles,
                Permissions = permissions
            };
        }


        public async Task LogoutAsync(
    LogoutRequest request,
    CancellationToken cancellationToken = default)
        {
            var tokenHash =
                _refreshTokenService.HashToken(request.RefreshToken);

            var tokenInfo = await _context.RefreshTokens
                .AsNoTracking()
                .Where(x => x.TokenHash == tokenHash)
                .Select(x => new
                {
                    x.TenantId,
                    x.UserId,
                    x.SessionId
                })
                .SingleOrDefaultAsync(cancellationToken);

            // Logout is idempotent.
            if (tokenInfo is null)
            {
                return;
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.ReadCommitted,
                    cancellationToken);

            await LockSessionAsync(
                tokenInfo.SessionId,
                cancellationToken);

            await RevokeSessionAsync(
                tokenInfo.TenantId,
                tokenInfo.UserId,
                tokenInfo.SessionId,
                "User logged out",
                DateTime.UtcNow,
                cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        private async Task LockSessionAsync(
            Guid sessionId,
            CancellationToken cancellationToken)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"SELECT pg_advisory_xact_lock(hashtextextended({sessionId.ToString()}, 0))",
                cancellationToken);

            //Imagine the frontend sends two refresh requests simultaneously. Without concurrency protection, both requests could read the same valid refresh token and generate two different replacement tokens.
        }

        private async Task RevokeSessionAsync(
    Guid tenantId,
    Guid userId,
    Guid sessionId,
    string reason,
    DateTime now,
    CancellationToken cancellationToken)
        {
            await _context.RefreshTokens
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.UserId == userId &&
                    x.SessionId == sessionId &&
                    x.RevokedAtUtc == null)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(x => x.RevokedAtUtc, (DateTime?)now)
                        .SetProperty(x => x.RevocationReason, reason)
                        .SetProperty(x => x.UpdatedAtUtc, (DateTime?)now),
                    cancellationToken);
        }
    }
}