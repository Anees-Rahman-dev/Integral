using FluentValidation;
using Integral.IdentityService.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Application.Validators
{
    public class LogoutRequestValidator : AbstractValidator<LogoutRequest>
    {
        public LogoutRequestValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty()
                .MaximumLength(512);
        }
    }

}
