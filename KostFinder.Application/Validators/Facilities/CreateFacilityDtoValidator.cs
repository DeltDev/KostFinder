using FluentValidation;
using KostFinder.Application.DTOs.Facilities;

namespace KostFinder.Application.Validators.Facilities;

public class CreateFacilityDtoValidator : AbstractValidator<CreateFacilityDto>
{
    public CreateFacilityDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Facility name is required.")
            .MaximumLength(100).WithMessage("Facility name must not exceed 100 characters.");

        RuleFor(x => x.IconName)
            .NotEmpty().WithMessage("Icon name is required.")
            .MaximumLength(50).WithMessage("Icon name must not exceed 50 characters.");

        RuleFor(x => x.FacilityCategory)
            .IsInEnum().WithMessage("Facility category is invalid.");
    }
}
