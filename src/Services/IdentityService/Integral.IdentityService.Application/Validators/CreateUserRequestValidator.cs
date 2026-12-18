using FluentValidation;
using Integral.IdentityService.Application.DTOs;

namespace Integral.IdentityService.Application.Validators
{
    public sealed class CreateUserRequestValidator
        : AbstractValidator<CreateUserRequest>
    {
        public CreateUserRequestValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(256);

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(12)
                .MaximumLength(128)
                .Matches("[A-Z]")
                .Matches("[a-z]")
                .Matches("[0-9]")
                .Matches("[^a-zA-Z0-9]");

            RuleFor(x => x.RoleIds)
                .NotEmpty()
                .Must(ids => ids != null &&
                    ids.Count == ids.Distinct().Count())
                .WithMessage("Duplicate roles are not allowed.");

            RuleForEach(x => x.RoleIds)
                .NotEmpty();
        }
    }
}