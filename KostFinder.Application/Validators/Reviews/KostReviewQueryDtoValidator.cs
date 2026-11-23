using FluentValidation;
using KostFinder.Application.DTOs.Reviews;

namespace KostFinder.Application.Validators.Reviews;

public class KostReviewQueryDtoValidator : AbstractValidator<KostReviewQueryDto>
{
    public KostReviewQueryDtoValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage("Page number must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 50).WithMessage("Page size must be between 1 and 50.");

        RuleFor(x => x.SearchTerm)
            .MaximumLength(255).WithMessage("Search term must not exceed 255 characters.")
            .When(x => x.SearchTerm is not null);
    }
}
