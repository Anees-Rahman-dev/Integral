using Integral.IdentityService.Application.Interfaces;
using System.Security.Claims;

namespace Integral.IdentityService.API.Services
{
    public sealed class CurrentUserContext
        : ICurrentUserContext
    {
        //Accesses the current HTTP request context
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserContext(
            IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? User => //Represents the authenticated user
            _httpContextAccessor.HttpContext?.User;

        public bool IsAuthenticated =>
            User?.Identity?.IsAuthenticated == true;

        public Guid? UserId =>
            GetGuidClaim(ClaimTypes.NameIdentifier);

        public Guid? TenantId =>
            GetGuidClaim("tenant_id");

        public string? Email =>
            IsAuthenticated
                ? User?.FindFirst(ClaimTypes.Email)?.Value
                : null;

        public IReadOnlyCollection<string> Roles =>
            GetClaims(ClaimTypes.Role);

        public IReadOnlyCollection<string> Permissions =>
            GetClaims("permission");

        public bool HasPermission(string permission)
        {
            return IsAuthenticated &&
                User?.HasClaim("permission", permission) == true;
        }

        private Guid? GetGuidClaim(string claimType)
        {
            if (!IsAuthenticated)
                return null;

            var value = User?.FindFirst(claimType)?.Value;

            return Guid.TryParse(value, out var id)
                ? id
                : null;
        }

        private IReadOnlyCollection<string> GetClaims(
            string claimType)
        {
            if (!IsAuthenticated)
                return Array.Empty<string>();

            return User?.FindAll(claimType)
                .Select(claim => claim.Value)
                .Distinct()
                .ToArray()
                ?? Array.Empty<string>();
        }
    }
}
