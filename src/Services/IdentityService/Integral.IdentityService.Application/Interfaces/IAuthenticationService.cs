using Integral.IdentityService.Application.DTOs;

namespace Integral.IdentityService.Application.Interfaces
{
    public interface IAuthenticationService
    {
        Task<LoginResponse> LoginAsync(
            LoginRequest request,
            CancellationToken cancellationToken = default);
        ////This defines the authentication contract without exposing its implementation to the API layer.

        Task<LoginResponse> RefreshAsync(
            RefreshTokenRequest request,
            CancellationToken cancellationToken = default);

        Task LogoutAsync(
            LogoutRequest request,
            CancellationToken cancellationToken = default);
    }
}
