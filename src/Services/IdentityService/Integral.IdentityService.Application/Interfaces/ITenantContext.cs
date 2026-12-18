using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Application.Interfaces
{
    public interface ITenantContext
    {
        Guid? TenantId { get; }
    }
}
//Purpose: Provides the ID of the currently authenticated organization.