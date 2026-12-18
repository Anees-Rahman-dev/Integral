using Integral.IdentityService.Application.DTOs;

namespace Integral.IdentityService.Application.Interfaces
{
    public interface IRoleManagementService
    {
        Task<List<RoleResponse>> GetRolesAsync(
            CancellationToken cancellationToken = default);

        Task<RoleResponse> CreateRoleAsync(
            CreateRoleRequest request,
            CancellationToken cancellationToken = default);

        Task<List<PermissionResponse>> GetPermissionsAsync(
            CancellationToken cancellationToken = default);

        Task AssignPermissionsAsync(
            Guid roleId,
            AssignRolePermissionsRequest request,
            CancellationToken cancellationToken = default);
    }
}