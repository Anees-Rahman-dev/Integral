namespace Integral.IdentityService.Application.DTOs
{
    public sealed class AssignRolePermissionsRequest
    {
        public List<int> PermissionIds { get; set; } = new();
    }
}
