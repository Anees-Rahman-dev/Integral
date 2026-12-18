namespace Integral.IdentityService.Application.Interfaces
{
    public interface ICurrentUserContext : ITenantContext
    {
        Guid? UserId { get; }

        string? Email { get; }

        bool IsAuthenticated { get; }

        IReadOnlyCollection<string> Roles { get; }

        IReadOnlyCollection<string> Permissions { get; }

        bool HasPermission(string permission);
    }
}
//Purpose: Defines a reusable contract for accessing information about the currently authenticated user.
