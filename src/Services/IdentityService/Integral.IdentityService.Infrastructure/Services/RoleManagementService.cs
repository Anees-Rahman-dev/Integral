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
    public sealed class RoleManagementService
        : IRoleManagementService
    {
        private readonly IdentityDbContext _context;
        private readonly ManagementAccessGuard _accessGuard;

        public RoleManagementService(
            IdentityDbContext context,
            ManagementAccessGuard accessGuard)
        {
            _context = context;
            _accessGuard = accessGuard;
        }

        public async Task<List<RoleResponse>> GetRolesAsync(
            CancellationToken cancellationToken = default)
        {
            _accessGuard.RequireTenantId();

            return await _context.Roles
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .Select(x => new RoleResponse
                {
                    Id = x.Id,
                    Name = x.Name,
                    Permissions = x.RolePermissions
                        .Select(rp => new PermissionResponse
                        {
                            Id = rp.Permission.Id,
                            Code = rp.Permission.Code,
                            Description = rp.Permission.Description
                        })
                        .ToList()
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<RoleResponse> CreateRoleAsync(
            CreateRoleRequest request,
            CancellationToken cancellationToken = default)
        {
            var tenantId = _accessGuard.RequireTenantId();

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.ReadCommitted,
                    cancellationToken);

            await LockManagementAsync(
                tenantId, cancellationToken);

            await _accessGuard.RequireAdminAsync(
                "roles.manage", cancellationToken);

            var name = request.Name.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ConflictException(
                    "Role name cannot be empty.");
            }

            var normalizedName = name.ToLowerInvariant();

            var exists = await _context.Roles
                .AnyAsync(
                    x => x.Name.ToLower() == normalizedName,
                    cancellationToken);

            if (exists)
            {
                throw new ConflictException(
                    "A role with this name already exists.");
            }

            var role = new Role
            {
                TenantId = tenantId,
                Name = name
            };

            _context.Roles.Add(role);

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
                    "A conflicting role already exists.");
            }

            return new RoleResponse
            {
                Id = role.Id,
                Name = role.Name
            };
        }

        public async Task<List<PermissionResponse>>
            GetPermissionsAsync(
                CancellationToken cancellationToken = default)
        {
            _accessGuard.RequireTenantId();

            return await _context.Permissions
                .AsNoTracking()
                .OrderBy(x => x.Code)
                .Select(x => new PermissionResponse
                {
                    Id = x.Id,
                    Code = x.Code,
                    Description = x.Description
                })
                .ToListAsync(cancellationToken);
        }

        public async Task AssignPermissionsAsync(
            Guid roleId,
            AssignRolePermissionsRequest request,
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

            var role = await _context.Roles
                .Include(x => x.RolePermissions)
                .SingleOrDefaultAsync(
                    x => x.Id == roleId,
                    cancellationToken);

            if (role is null)
            {
                throw new NotFoundException(
                    "Role not found.");
            }

            if (role.Name == "Admin")
            {
                throw new ForbiddenException(
                    "The default Admin role cannot be modified.");
            }

            var desiredIds = request.PermissionIds
                .ToHashSet();

            var validIds = await _context.Permissions
                .Where(x => desiredIds.Contains(x.Id))
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            if (validIds.Count != desiredIds.Count)
            {
                throw new NotFoundException(
                    "One or more permissions were not found.");
            }

            if (desiredIds.Any(
                x => !allowedPermissions.Contains(x)))
            {
                throw new ForbiddenException(
                    "You cannot grant permissions " +
                    "that you do not possess.");
            }

            var existingIds = role.RolePermissions
                .Select(x => x.PermissionId)
                .ToHashSet();

            var permissionsToRemove = role.RolePermissions
                .Where(x => !desiredIds.Contains(
                    x.PermissionId))
                .ToList();

            _context.RolePermissions.RemoveRange(
                permissionsToRemove);

            foreach (var permissionId in desiredIds.Where(
                x => !existingIds.Contains(x)))
            {
                _context.RolePermissions.Add(
                    new RolePermission
                    {
                        TenantId = tenantId,
                        RoleId = role.Id,
                        PermissionId = permissionId
                    });
            }

            role.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(
                cancellationToken);

            await transaction.CommitAsync(
                cancellationToken);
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