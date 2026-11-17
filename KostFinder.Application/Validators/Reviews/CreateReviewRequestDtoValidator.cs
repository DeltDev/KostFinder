using FluentValidation;
using KostFinder.Application.DTOs.Reviews;

namespace KostFinder.Application.Validators.Reviews;

public class CreateReviewRequestDtoValidator : AbstractValidator<CreateReviewRequestDto>
{
    public const int MaxImages = 5;
    public const int MaxCommentLength = 1000;

    public CreateReviewRequestDtoValidator()
    {
        RuleFor(x => x.KostId)
            .NotEmpty().WithMessage("Kost id is required.");

        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5).WithMessage("Rating must be between 1 and 5.");

        RuleFor(x => x.CleanlinessRating)
            .InclusiveBetween(1, 5)
            .When(x => x.CleanlinessRating is not null)
            .WithMessage("Cleanliness rating must be between 1 and 5.");

        RuleFor(x => x.SafetyRating)
            .InclusiveBetween(1, 5)
            .When(x => x.SafetyRating is not null)
            .WithMessage("Safety rating must be between 1 and 5.");

        RuleFor(x => x.Comment)
            .NotEmpty().WithMessage("Comment is required.")
            .MaximumLength(MaxCommentLength)
            .WithMessage($"Comment must not exceed {MaxCommentLength} characters.");

        RuleFor(x => x.Images)
            .NotNull().WithMessage("Images cannot be null.")
            .Must(images => images is null || images.Count <= MaxImages)
            .WithMessage($"A review may carry at most {MaxImages} photos.")
            .Must(images => images is null || HasDistinctImagePaths(images))
            .WithMessage("The same photo cannot be included twice in one review.");

        RuleForEach(x => x.Images)
            .SetValidator(new CreateReviewImageDtoValidator())
            .When(x => x.Images is not null);
    }

    private static bool HasDistinctImagePaths(IReadOnlyList<CreateReviewImageDto> images) =>
        images
            .Select(image => image.ImagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count() == images.Count;
}
