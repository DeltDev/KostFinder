using FluentValidation;
using KostFinder.Application.Common.Helpers;
using KostFinder.Application.DTOs.Reviews;

namespace KostFinder.Application.Validators.Reviews;

public class CreateReviewImageDtoValidator : AbstractValidator<CreateReviewImageDto>
{
    public const string TempReviewImagesPrefix = "/images/temp/reviews/";
    public const string PermanentReviewImagesPrefix = "/images/reviews/";

    public CreateReviewImageDtoValidator()
    {
        RuleFor(x => x.ImagePath)
            .NotEmpty().WithMessage("Image path is required.")
            .MaximumLength(500).WithMessage("Image path must not exceed 500 characters.")
            .Must(path => BeValidReviewImagePath(path, isThumbnail: false))
            .WithMessage(
                $"Image path must be a relative .webp path under {TempReviewImagesPrefix} or {PermanentReviewImagesPrefix}.");

        RuleFor(x => x.ThumbnailPath)
            .NotEmpty().WithMessage("Thumbnail path is required.")
            .MaximumLength(500).WithMessage("Thumbnail path must not exceed 500 characters.")
            .Must(path => BeValidReviewImagePath(path, isThumbnail: true))
            .WithMessage(
                $"Thumbnail path must be a relative _thumb.webp path under {TempReviewImagesPrefix} or {PermanentReviewImagesPrefix}.");

        RuleFor(x => x.Caption)
            .NotEmpty().WithMessage("Caption is required.")
            .MaximumLength(255).WithMessage("Caption must not exceed 255 characters.");
    }

    private static bool BeValidReviewImagePath(string? path, bool isThumbnail) =>
        ImagePathValidatorHelper.IsStrictStoredWebpPath(
            path,
            isThumbnail,
            TempReviewImagesPrefix,
            PermanentReviewImagesPrefix);
}
