using Microsoft.EntityFrameworkCore;
using Integral.IdentityService.Application.DTOs;
using Integral.IdentityService.Application.Exceptions;
using Integral.IdentityService.Application.Interfaces;
using Integral.IdentityService.Infrastructure.Persistence;

namespace Integral.IdentityService.Infrastructure.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IdentityDbContext _context;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenService _jwtTokenService;

        public AuthenticationService(
            IdentityDbContext context,
            IPasswordHasher passwordHasher,
            IJwtTokenService jwtTokenService)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _jwtTokenService = jwtTokenService;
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

            // Retrieve permissions through assigned roles.
            var permissions = user.UserRoles
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.Permission.Code)
                .Distinct()
                .ToList();

            // Generate JWT access token.
            var (token, expiresAtUtc) =
                _jwtTokenService.GenerateAccessToken(
                    user, roles, permissions);

            return new LoginResponse
            {
                UserId = user.Id,
                TenantId = tenant.Id,
                FullName = user.FullName,
                Email = user.Email,
                OrganizationName = tenant.Name,
                AccessToken = token,
                ExpiresAtUtc = expiresAtUtc,
                Roles = roles,
                Permissions = permissions
            };
        }
    }
}
