using Integral.IdentityService.API.Authorization;
using Integral.IdentityService.Application.DTOs;
using Integral.IdentityService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Integral.IdentityService.API.Controllers
{
    [ApiController]
    [Route("api/permissions")]
    [Authorize(Roles = "Admin")]
    [HasPermission("roles.manage")]
    public sealed class PermissionsController : ControllerBase
    {
        private readonly IRoleManagementService _roleService;

        public PermissionsController(
            IRoleManagementService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]
        public async Task<ActionResult<List<PermissionResponse>>>
            GetPermissions(CancellationToken cancellationToken)
        { 
            var permissions =
                await _roleService.GetPermissionsAsync(
                    cancellationToken);

            return Ok(permissions);
        }
    }
}