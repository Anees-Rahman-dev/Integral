using FluentValidation;
using Integral.IdentityService.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Application.Validators
{
    public class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
    {
        public RefreshTokenRequestValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty()
                .MaximumLength(512);
        }
    }
}
