using FluentValidation;
using Integral.IdentityService.API.Authorization;
using Integral.IdentityService.Application.DTOs;
using Integral.IdentityService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Integral.IdentityService.API.Controllers
{
    [ApiController]
    [Route("api/roles")]
    [Authorize(Roles = "Admin")]
    [HasPermission("roles.manage")]
    public sealed class RolesController : ControllerBase
    {
        private readonly IRoleManagementService _roleService;

        public RolesController(
            IRoleManagementService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]

        public async Task<ActionResult<List<RoleResponse>>>
            GetRoles(CancellationToken cancellationToken)
        {
            var roles = await _roleService.GetRolesAsync(
                cancellationToken);

            return Ok(roles);
        }

        [HttpPost]
        public async Task<ActionResult<RoleResponse>>
            CreateRole(
                CreateRoleRequest request,
                [FromServices]
                IValidator<CreateRoleRequest> validator,
                CancellationToken cancellationToken)
        {
            var validation = await validator.ValidateAsync(
                request, cancellationToken);

            if (!validation.IsValid)
            {
                foreach (var error in validation.Errors)
                {
                    ModelState.AddModelError(
                        error.PropertyName,
                        error.ErrorMessage);
                }

                return ValidationProblem(ModelState);
            }

            var role = await _roleService.CreateRoleAsync(
                request, cancellationToken);

            return StatusCode(
                StatusCodes.Status201Created,
                role);
        }

        [HttpPut("{roleId:guid}/permissions")]
        public async Task<IActionResult> AssignPermissions(
            Guid roleId,
            AssignRolePermissionsRequest request,
            [FromServices]
            IValidator<AssignRolePermissionsRequest> validator,
            CancellationToken cancellationToken)
        {
            var validation = await validator.ValidateAsync(
                request, cancellationToken);

            if (!validation.IsValid)
            {
                foreach (var error in validation.Errors)
                {
                    ModelState.AddModelError(
                        error.PropertyName,
                        error.ErrorMessage);
                }

                return ValidationProblem(ModelState);
            }

            await _roleService.AssignPermissionsAsync(
                roleId, request, cancellationToken);

            return NoContent();
        }
    }
}