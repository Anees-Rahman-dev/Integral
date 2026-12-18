using FluentValidation;
using Integral.IdentityService.Application.DTOs;

namespace Integral.IdentityService.Application.Validators
{
    public sealed class AssignRolePermissionsRequestValidator
        : AbstractValidator<AssignRolePermissionsRequest>
    {
        public AssignRolePermissionsRequestValidator()
        {
            RuleFor(x => x.PermissionIds)
                .NotNull()
                .Must(ids => ids != null &&
                    ids.Count == ids.Distinct().Count())
                .WithMessage(
                    "Duplicate permissions are not allowed.");

            RuleForEach(x => x.PermissionIds)
                .GreaterThan(0);
        }
    }
}