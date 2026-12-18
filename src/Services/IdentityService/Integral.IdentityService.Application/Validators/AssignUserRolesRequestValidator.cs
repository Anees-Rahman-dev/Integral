using FluentValidation;
using Integral.IdentityService.Application.DTOs;

namespace Integral.IdentityService.Application.Validators
{
    public sealed class AssignUserRolesRequestValidator
        : AbstractValidator<AssignUserRolesRequest>
    {
        public AssignUserRolesRequestValidator()
        {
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