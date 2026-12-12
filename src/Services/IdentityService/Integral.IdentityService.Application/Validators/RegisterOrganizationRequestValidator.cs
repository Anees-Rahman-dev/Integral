using FluentValidation;
using Integral.IdentityService.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Application.Validators
{

     //Why FluentValidation?
    //Instead of writing multiple if conditions inside controllers, FluentValidation allows us to maintain validation rules in dedicated classes.
    //This improves separation of concerns, readability, reusability and testability.
    public class RegisterOrganizationRequestValidator
    : AbstractValidator<RegisterOrganizationRequest>
    {
        public RegisterOrganizationRequestValidator()
        {
            RuleFor(x => x.OrganizationName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Slug)
                .NotEmpty()
                .MinimumLength(3)
                .MaximumLength(50)
                .Matches("^[a-z0-9]+(-[a-z0-9]+)*$")
                .WithMessage(
                    "Slug must contain lowercase letters, numbers and hyphens.");

            RuleFor(x => x.FullName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(254);

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(12)
                .MaximumLength(128);
        }
    }
}
