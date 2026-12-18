using FluentValidation;
using Integral.IdentityService.Application.DTOs;

namespace Integral.IdentityService.Application.Validators
{
    public sealed class CreateRoleRequestValidator
        : AbstractValidator<CreateRoleRequest>
    {
        public CreateRoleRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);
        }
    }
}