using Integral.IdentityService.Application.Exceptions;
using Integral.IdentityService.Application.Interfaces;
using Integral.IdentityService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Integral.IdentityService.Infrastructure.Services
{
    public sealed class ManagementAccessGuard
    {
        private readonly IdentityDbContext _context;
        private readonly ICurrentUserContext _currentUser;

        public ManagementAccessGuard(
            IdentityDbContext context,
            ICurrentUserContext currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public Guid RequireTenantId()
        {
            var tenantId = _currentUser.TenantId;

            if (!_currentUser.IsAuthenticated ||
                tenantId is null ||
                tenantId == Guid.Empty)
            {
                throw new ForbiddenException(
                    "A valid tenant context is required.");
            }

            return tenantId.Value;
        }

        public async Task<HashSet<int>> RequireAdminAsync(
            string requiredPermission,
            CancellationToken cancellationToken = default)
        {
            var tenantId = RequireTenantId();
            var userId = _currentUser.UserId;

            if (userId is null || userId == Guid.Empty)
            {
                throw new ForbiddenException(
                    "A valid user context is required.");
            }

            var user = await _context.Users
                .AsNoTracking()
                .Include(x => x.UserRoles)
                    .ThenInclude(x => x.Role)
                        .ThenInclude(x => x.RolePermissions)
                            .ThenInclude(x => x.Permission)
                .SingleOrDefaultAsync(
                    x => x.Id == userId &&
                         x.TenantId == tenantId &&
                         x.IsActive &&
                         x.Tenant.IsActive,
                    cancellationToken);

            if (user is null ||
                !user.UserRoles.Any(
                    x => x.Role.Name == "Admin"))
            {
                throw new ForbiddenException(
                    "Administrator access is required.");
            }

            var permissions = user.UserRoles
                .SelectMany(x => x.Role.RolePermissions)
                .Select(x => x.Permission)
                .ToList();

            if (!permissions.Any(
                x => x.Code == requiredPermission))
            {
                throw new ForbiddenException(
                    "The required permission is missing.");
            }

            return permissions
                .Select(x => x.Id)
                .ToHashSet();
        }
    }
}