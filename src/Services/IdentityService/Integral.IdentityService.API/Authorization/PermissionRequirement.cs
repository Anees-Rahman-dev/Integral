using Integral.IdentityService.Domain.Entities;
using Microsoft.AspNetCore.Authorization;

namespace Integral.IdentityService.API.Authorization
{
    public sealed class PermissionRequirement
        : IAuthorizationRequirement
    {
        public string Permission { get; }

        public PermissionRequirement(string permission)
        {
            Permission = permission;
        }
    }
}
//Purpose: Represents the permission required to execute a particular operation.
//For example, if someone attempts to approve an expense, the requirement could be expenses.approve.manager.