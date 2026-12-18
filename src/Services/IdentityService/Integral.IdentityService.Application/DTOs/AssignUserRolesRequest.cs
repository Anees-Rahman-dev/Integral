namespace Integral.IdentityService.Application.DTOs
{
    public sealed class AssignUserRolesRequest
    {
        public List<Guid> RoleIds { get; set; } = new();
    }
}