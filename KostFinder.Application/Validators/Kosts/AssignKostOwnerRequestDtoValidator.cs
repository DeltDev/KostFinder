using FluentValidation;
using KostFinder.Application.DTOs.Kosts;

namespace KostFinder.Application.Validators.Kosts;

public class AssignKostOwnerRequestDtoValidator : AbstractValidator<AssignKostOwnerRequestDto>
{
    public AssignKostOwnerRequestDtoValidator()
    {
        RuleFor(x => x.OwnerId)
            .Must(id => !id.HasValue || id.Value != Guid.Empty)
            .WithMessage("Owner ID must not be an empty GUID.");
    }
}
