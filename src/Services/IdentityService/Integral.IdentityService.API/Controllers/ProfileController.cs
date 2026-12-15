using Integral.IdentityService.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Integral.IdentityService.API.Controllers
{
    [ApiController]
    [Route("api/profile")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        [HttpGet("me")]
        public IActionResult GetProfile()
        {
            return Ok(new
            {
                Message = "Authentication successful",

                Claims = User.Claims.Select(claim => new
                {
                    claim.Type,
                    claim.Value
                })
            });
        }
    }
    //This is a temporary development endpoint for inspecting the authenticated user's claims. We will later replace it with a proper profile response rather than exposing every claim.
}
