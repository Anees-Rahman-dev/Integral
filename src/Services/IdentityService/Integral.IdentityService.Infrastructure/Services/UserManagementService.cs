using Integral.IdentityService.Application.DTOs;
using Integral.IdentityService.Application.Exceptions;
using Integral.IdentityService.Application.Interfaces;
using Integral.IdentityService.Domain.Entities;
using Integral.IdentityService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Data;

namespace Integral.IdentityService.Infrastructure.Services
{
    public sealed class UserManagementService
        : IUserManagementService
    {
        private readonly IdentityDbContext _context;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ManagementAccessGuard _accessGuard;

        public UserManagementService(
            IdentityDbContext context,
            IPasswordHasher passwordHasher,
            ManagementAccessGuard accessGuard)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _accessGuard = accessGuard;
        }

        public async Task<List<UserSummaryResponse>> GetUsersAsync(
            CancellationToken cancellationToken = default)
        {
            _accessGuard.RequireTenantId();

            return await _context.Users
                .AsNoTracking()
                .OrderBy(x => x.FullName)
                .Select(x => new UserSummaryResponse
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    Email = x.Email,
                    IsActive = x.IsActive,
                    Roles = x.UserRoles
                        .Select(ur => ur.Role.Name)
                        .ToList()
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<UserSummaryResponse> GetUserByIdAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            _accessGuard.RequireTenantId();

            var user = await _context.Users
                .AsNoTracking()
                .Where(x => x.Id == userId)
                .Select(x => new UserSummaryResponse
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    Email = x.Email,
                    IsActive = x.IsActive,
                    Roles = x.UserRoles
                        .Select(ur => ur.Role.Name)
                        .ToList()
                })
                .SingleOrDefaultAsync(cancellationToken);

            return user ?? throw new NotFoundException(
                "User not found.");
        }

        public async Task<UserSummaryResponse> CreateUserAsync(
            CreateUserRequest request,
            CancellationToken cancellationToken = default)
        {
            var tenantId = _accessGuard.RequireTenantId();

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.ReadCommitted,
                    cancellationToken);

            await LockManagementAsync(
                tenantId, cancellationToken);

            var allowedPermissions =
                await _accessGuard.RequireAdminAsync(
                    "users.manage", cancellationToken);

            var email = request.Email.Trim().ToLowerInvariant();

            var emailExists = await _context.Users
                .AnyAsync(x => x.Email == email,
                    cancellationToken);

            if (emailExists)
            {
                throw new ConflictException(
                    "A user with this email already exists.");
            }

            var tenant = await _context.Tenants
                .Include(x => x.Plan)
                .SingleOrDefaultAsync(
                    x => x.Id == tenantId && x.IsActive,
                    cancellationToken);

            if (tenant is null)
            {
                throw new NotFoundException(
                    "Organization not found.");
            }

            var userCount = await _context.Users
                .CountAsync(cancellationToken);

            if (userCount >= tenant.Plan.MaxUsers)
            {
                throw new ConflictException(
                    "Your subscription user limit has been reached.");
            }

            var roles = await GetAssignableRolesAsync(
                request.RoleIds,
                allowedPermissions,
                cancellationToken);

            var user = new User
            {
                TenantId = tenantId,
                FullName = request.FullName.Trim(),
                Email = email,
                IsActive = true
            };

            user.PasswordHash =
                _passwordHasher.HashPassword(
                    user, request.Password);

            _context.Users.Add(user);

            foreach (var role in roles)
            {
                _context.UserRoles.Add(new UserRole
                {
                    TenantId = tenantId,
                    UserId = user.Id,
                    RoleId = role.Id
                });
            }

            try
            {
                await _context.SaveChangesAsync(
                    cancellationToken);

                await transaction.CommitAsync(
                    cancellationToken);
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is PostgresException pg &&
                      pg.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                throw new ConflictException(
                    "A conflicting user record already exists.");
            }

            return new UserSummaryResponse
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                IsActive = user.IsActive,
                Roles = roles.Select(x => x.Name).ToList()
            };
        }

        public async Task AssignRolesAsync(
            Guid userId,
            AssignUserRolesRequest request,
            CancellationToken cancellationToken = default)
        {
            var tenantId = _accessGuard.RequireTenantId();

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.ReadCommitted,
                    cancellationToken);

            await LockManagementAsync(
                tenantId, cancellationToken);

            var allowedPermissions =
                await _accessGuard.RequireAdminAsync(
                    "roles.manage", cancellationToken);

            await _accessGuard.RequireAdminAsync(
                "users.manage", cancellationToken);

            var user = await _context.Users
                .Include(x => x.UserRoles)
                    .ThenInclude(x => x.Role)
                .SingleOrDefaultAsync(
                    x => x.Id == userId,
                    cancellationToken);

            if (user is null)
            {
                throw new NotFoundException(
                    "User not found.");
            }

            if (user.UserRoles.Any(
                x => x.Role.Name == "Admin"))
            {
                throw new ForbiddenException(
                    "Administrator roles cannot be modified " +
                    "through this endpoint.");
            }

            var roles = await GetAssignableRolesAsync(
                request.RoleIds,
                allowedPermissions,
                cancellationToken);

            var desiredIds = roles
                .Select(x => x.Id)
                .ToHashSet();

            var existingIds = user.UserRoles
                .Select(x => x.RoleId)
                .ToHashSet();

            var rolesToRemove = user.UserRoles
                .Where(x => !desiredIds.Contains(x.RoleId))
                .ToList();

            _context.UserRoles.RemoveRange(rolesToRemove);

            foreach (var role in roles.Where(
                x => !existingIds.Contains(x.Id)))
            {
                _context.UserRoles.Add(new UserRole
                {
                    TenantId = tenantId,
                    UserId = user.Id,
                    RoleId = role.Id
                });
            }

            user.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(
                cancellationToken);

            await transaction.CommitAsync(
                cancellationToken);
        }

        private async Task<List<Role>> GetAssignableRolesAsync(
            List<Guid> roleIds,
            HashSet<int> allowedPermissions,
            CancellationToken cancellationToken)
        {
            var distinctIds = roleIds.Distinct().ToList();

            if (distinctIds.Count == 0)
            {
                throw new ConflictException(
                    "At least one role is required.");
            }

            var roles = await _context.Roles
                .Include(x => x.RolePermissions)
                .Where(x => distinctIds.Contains(x.Id))
                .ToListAsync(cancellationToken);

            if (roles.Count != distinctIds.Count)
            {
                throw new NotFoundException(
                    "One or more roles were not found.");
            }

            if (roles.Any(x => x.Name == "Admin"))
            {
                throw new ForbiddenException(
                    "The Admin role cannot be assigned " +
                    "through this endpoint.");
            }

            if (roles.SelectMany(x => x.RolePermissions)
                .Any(x => !allowedPermissions.Contains(
                    x.PermissionId)))
            {
                throw new ForbiddenException(
                    "You cannot grant permissions " +
                    "that you do not possess.");
            }

            return roles;
        }

        private async Task LockManagementAsync(
            Guid tenantId,
            CancellationToken cancellationToken)
        {
            var lockKey = $"identity-management:{tenantId}";

            await _context.Database
                .ExecuteSqlInterpolatedAsync(
                    $"SELECT pg_advisory_xact_lock(hashtextextended({lockKey}, 0))",
                    cancellationToken);
        }
    }
}