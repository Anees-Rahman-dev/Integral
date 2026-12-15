using FluentValidation;
using Integral.IdentityService.Application.DTOs;
using Integral.IdentityService.Application.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using static System.Net.WebRequestMethods;
using Microsoft.AspNetCore.Authorization;

namespace Integral.IdentityService.API.Controllers
{
    [ApiController]
    [Route("api/auth")]

    //This controller only handles HTTP - related responsibilities: receiving the request, executing validation, calling the service and returning the response.
    public class AuthController : ControllerBase
    {
        private readonly IOrganizationRegistrationService _registrationService;

        private readonly IValidator<RegisterOrganizationRequest>_validator;

        private readonly IAuthenticationService _authenticationService;

        private readonly IValidator<LoginRequest> _loginValidator;

        public AuthController(
             IOrganizationRegistrationService registrationService,
             IValidator<RegisterOrganizationRequest> validator,
             IAuthenticationService authenticationService,
             IValidator<LoginRequest> loginValidator)
        {
            _registrationService = registrationService;
            _validator = validator;
            _authenticationService = authenticationService;
            _loginValidator = loginValidator;
        }

        [HttpPost("register-organization")]
        public async Task<IActionResult> RegisterOrganization(
            [FromBody] RegisterOrganizationRequest request,
            CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(
                request, cancellationToken);

            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(
                        error.PropertyName,
                        error.ErrorMessage);
                }

                return ValidationProblem(ModelState);
            }

            var response = await _registrationService.RegisterAsync(
                request, cancellationToken);

            return StatusCode(
                StatusCodes.Status201Created,
                response);
        }

        [AllowAnonymous] // Why are we using AllowAnonymous? : The user does not have a JWT token before logging in. Therefore, the login endpoint must be accessible without authentication.
        [HttpPost("login")]
        public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
        {
            var validationResult =
                await _loginValidator.ValidateAsync(
                    request, cancellationToken);

            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(
                        error.PropertyName,
                        error.ErrorMessage);
                }

                return ValidationProblem(ModelState);
            }

            var response =
                await _authenticationService.LoginAsync(
                    request, cancellationToken);

            return Ok(response);
        }
    }
}
