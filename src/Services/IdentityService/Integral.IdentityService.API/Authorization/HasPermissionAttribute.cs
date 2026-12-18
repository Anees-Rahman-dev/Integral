using Microsoft.AspNetCore.Authorization;

namespace Integral.IdentityService.API.Authorization
{
    public sealed class HasPermissionAttribute : AuthorizeAttribute
    {
        public const string PolicyPrefix = "Permission:";

        public HasPermissionAttribute(string permission)
        {
            Policy = PolicyPrefix + permission;
        }

    }
    //Instead of repeatedly writing lengthy authorization configurations inside controllers, we can simply use:
}