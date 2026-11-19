using FluentValidation;
using KostFinder.Application.DTOs.Facilities;

namespace KostFinder.Application.Validators.Facilities;

public class FacilityQueryDtoValidator : AbstractValidator<FacilityQueryDto>
{
    public FacilityQueryDtoValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage("Page number must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 1000).WithMessage("Page size must be between 1 and 1000.");

        RuleFor(x => x.SearchTerm)
            .MaximumLength(255).WithMessage("Search term must not exceed 255 characters.")
            .When(x => x.SearchTerm is not null);
    }
}
