using FluentValidation;
using KostFinder.Application.DTOs.Reviews;

namespace KostFinder.Application.Validators.Reviews;

public class ReviewQueryDtoValidator : AbstractValidator<ReviewQueryDto>
{
    public ReviewQueryDtoValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage("Page number must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 1000).WithMessage("Page size must be between 1 and 1000.");

        RuleFor(x => x.SearchTerm)
            .MaximumLength(255).WithMessage("Search term must not exceed 255 characters.")
            .When(x => x.SearchTerm is not null);

        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5).WithMessage("Rating must be between 1 and 5.")
            .When(x => x.Rating.HasValue);

        RuleFor(x => x.MaxRating)
            .InclusiveBetween(1, 5).WithMessage("Maximum rating must be between 1 and 5.")
            .When(x => x.MaxRating.HasValue);

        RuleFor(x => x.MaxRating)
            .GreaterThanOrEqualTo(x => x.Rating!.Value)
            .WithMessage("Maximum rating cannot be less than rating.")
            .When(x => x.Rating.HasValue && x.MaxRating.HasValue);
    }
}
