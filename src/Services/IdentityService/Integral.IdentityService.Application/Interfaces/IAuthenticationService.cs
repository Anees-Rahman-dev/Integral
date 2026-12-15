using Integral.IdentityService.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace Integral.IdentityService.Application.Interfaces
{
    public interface IAuthenticationService
    {
        Task<LoginResponse> LoginAsync(
            LoginRequest request,
            CancellationToken cancellationToken = default);
    }
    //This defines the authentication contract without exposing its implementation to the API layer.
}
