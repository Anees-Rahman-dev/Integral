using Integral.IdentityService.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Application.Interfaces
{
    public interface IOrganizationRegistrationService
    {
        Task<RegisterOrganizationResponse> RegisterAsync(
            RegisterOrganizationRequest request,
            CancellationToken cancellationToken = default);
    }
}
