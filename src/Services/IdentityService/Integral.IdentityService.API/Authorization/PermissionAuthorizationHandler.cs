using Microsoft.AspNetCore.Authorization;

namespace Integral.IdentityService.API.Authorization
{
    public sealed class PermissionAuthorizationHandler
        : AuthorizationHandler<PermissionRequirement>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement)
        {
            if (context.User.Identity?.IsAuthenticated == true
                && context.User.HasClaim(
                    "permission",
                    requirement.Permission))
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
//Purpose: Checks whether the authenticated user's JWT contains the required permission.