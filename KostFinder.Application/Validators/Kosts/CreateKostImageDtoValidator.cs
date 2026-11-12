using FluentValidation;
using KostFinder.Application.Common.Helpers;
using KostFinder.Application.DTOs.Kosts;

namespace KostFinder.Application.Validators.Kosts;

public class CreateKostImageDtoValidator : AbstractValidator<CreateKostImageDto>
{
    public const string TempKostImagesPrefix = "/images/temp/kosts/";
    public const string PermanentKostImagesPrefix = "/images/kosts/";

    private readonly string[] _allowedPrefixes;

    public CreateKostImageDtoValidator()
        : this(allowPermanentPaths: false)
    {
    }

    public CreateKostImageDtoValidator(bool allowPermanentPaths)
    {
        _allowedPrefixes = allowPermanentPaths
            ? [TempKostImagesPrefix, PermanentKostImagesPrefix]
            : [TempKostImagesPrefix];

        var allowedPrefixesLabel = string.Join(" or ", _allowedPrefixes);

        RuleFor(x => x.ImagePath)
            .NotEmpty().WithMessage("Image path is required.")
            .MaximumLength(500).WithMessage("Image path must not exceed 500 characters.")
            .Must(path => BeValidKostImagePath(path, isThumbnail: false))
            .WithMessage($"Image path must be a relative .webp path under {allowedPrefixesLabel}.");

        RuleFor(x => x.ThumbnailPath)
            .NotEmpty().WithMessage("Thumbnail path is required.")
            .MaximumLength(500).WithMessage("Thumbnail path must not exceed 500 characters.")
            .Must(path => BeValidKostImagePath(path, isThumbnail: true))
            .WithMessage($"Thumbnail path must be a relative _thumb.webp path under {allowedPrefixesLabel}.");

        RuleFor(x => x.Caption)
            .NotNull().WithMessage("Caption cannot be null.")
            .MaximumLength(255).WithMessage("Caption must not exceed 255 characters.");

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0).WithMessage("Display order must be zero or greater.");
    }

    private bool BeValidKostImagePath(string? path, bool isThumbnail) =>
        ImagePathValidatorHelper.IsStrictStoredWebpPath(path, isThumbnail, _allowedPrefixes);
}
