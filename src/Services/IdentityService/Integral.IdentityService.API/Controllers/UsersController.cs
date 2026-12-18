using FluentValidation;
using Integral.IdentityService.API.Authorization;
using Integral.IdentityService.Application.DTOs;
using Integral.IdentityService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Integral.IdentityService.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]
    [HasPermission("users.manage")]
    public sealed class UsersController : ControllerBase
    {
        private readonly IUserManagementService _userService;
        private readonly ITenantContext _tenantContext;

        public UsersController(
            IUserManagementService userService,
            ITenantContext tenantContext)
        {
            _userService = userService;
            _tenantContext = tenantContext;
        }

        [HttpGet]
        public async Task<ActionResult<List<UserSummaryResponse>>>
            GetUsers(CancellationToken cancellationToken)
        {
            if (_tenantContext.TenantId is null ||
                _tenantContext.TenantId == Guid.Empty)
            {
                return Forbid();
            }

            var users = await _userService.GetUsersAsync(
                cancellationToken);

            return Ok(users);
        }

        [HttpGet("{userId:guid}")]
        public async Task<ActionResult<UserSummaryResponse>>
            GetUserById(
                Guid userId,
                CancellationToken cancellationToken)
        {
            if (_tenantContext.TenantId is null ||
                _tenantContext.TenantId == Guid.Empty)
            {
                return Forbid();
            }

            var user = await _userService.GetUserByIdAsync(
                userId, cancellationToken);

            return Ok(user);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<UserSummaryResponse>>
            CreateUser(
                CreateUserRequest request,
                [FromServices]
                IValidator<CreateUserRequest> validator,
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

            var user = await _userService.CreateUserAsync(
                request, cancellationToken);

            return CreatedAtAction(
                nameof(GetUserById),
                new { userId = user.Id },
                user);
        }

        [HttpPut("{userId:guid}/roles")]
        [Authorize(Roles = "Admin")]
        [HasPermission("roles.manage")]
        public async Task<IActionResult> AssignRoles(
            Guid userId,
            AssignUserRolesRequest request,
            [FromServices]
            IValidator<AssignUserRolesRequest> validator,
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

            await _userService.AssignRolesAsync(
                userId, request, cancellationToken);

            return NoContent();
        }
    }
}