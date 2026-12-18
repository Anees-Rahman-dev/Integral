using Integral.IdentityService.Application.DTOs;

namespace Integral.IdentityService.Application.Interfaces
{
    public interface IUserManagementService
    {
        Task<List<UserSummaryResponse>> GetUsersAsync(
            CancellationToken cancellationToken = default);

        Task<UserSummaryResponse> GetUserByIdAsync(
            Guid userId,
            CancellationToken cancellationToken = default);

        Task<UserSummaryResponse> CreateUserAsync(
            CreateUserRequest request,
            CancellationToken cancellationToken = default);

        Task AssignRolesAsync(
            Guid userId,
            AssignUserRolesRequest request,
            CancellationToken cancellationToken = default);
    }
}