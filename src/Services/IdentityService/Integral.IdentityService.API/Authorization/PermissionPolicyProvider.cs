using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace Integral.IdentityService.API.Authorization
{
    public sealed class PermissionPolicyProvider
        : DefaultAuthorizationPolicyProvider
    {
        public PermissionPolicyProvider(
            IOptions<AuthorizationOptions> options)
            : base(options)
        {
        }

        public override Task<AuthorizationPolicy?> GetPolicyAsync(
            string policyName)
        {
            if (!policyName.StartsWith(
                    HasPermissionAttribute.PolicyPrefix,
                    StringComparison.Ordinal))
            {
                return base.GetPolicyAsync(policyName);
            }

            var permission = policyName[
                HasPermissionAttribute.PolicyPrefix.Length..];

            var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddRequirements(
                    new PermissionRequirement(permission))
                .Build();

            return Task.FromResult<AuthorizationPolicy?>(policy);
        }
    }
}

//Why dynamic policies?
//Imagine Integral eventually contains 100 different permissions. Without a dynamic policy provider, we might have to register each permission policy individually.