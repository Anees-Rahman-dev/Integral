using Integral.IdentityService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Integral.IdentityService.API.Controllers
{
    [ApiController]
    [Route("api/profile")]
    [Authorize]
    public sealed class ProfileController : ControllerBase
    {
        private readonly ICurrentUserContext _currentUser;

        public ProfileController(
            ICurrentUserContext currentUser)
        {
            _currentUser = currentUser;
        }

        [HttpGet("me")]
        public IActionResult GetMe()
        {
            if (_currentUser.UserId is null ||
                _currentUser.UserId == Guid.Empty ||
                _currentUser.TenantId is null ||
                _currentUser.TenantId == Guid.Empty)
            {
                return Forbid();
            }

            return Ok(new
            {
                _currentUser.UserId,
                _currentUser.TenantId,
                _currentUser.Email,
                _currentUser.Roles,
                _currentUser.Permissions
            });
        }
    }
}