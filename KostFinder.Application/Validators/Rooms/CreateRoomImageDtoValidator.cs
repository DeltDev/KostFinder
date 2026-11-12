using FluentValidation;
using KostFinder.Application.Common.Helpers;
using KostFinder.Application.DTOs.Rooms;

namespace KostFinder.Application.Validators.Rooms;

public class CreateRoomImageDtoValidator : AbstractValidator<CreateRoomImageDto>
{
    public const string TempRoomImagesPrefix = "/images/temp/rooms/";
    public const string PermanentRoomImagesPrefix = "/images/rooms/";

    private readonly string[] _allowedPrefixes;

    public CreateRoomImageDtoValidator()
        : this(allowPermanentPaths: false)
    {
    }

    public CreateRoomImageDtoValidator(bool allowPermanentPaths)
    {
        _allowedPrefixes = allowPermanentPaths
            ? [TempRoomImagesPrefix, PermanentRoomImagesPrefix]
            : [TempRoomImagesPrefix];

        var allowedPrefixesLabel = string.Join(" or ", _allowedPrefixes);

        RuleFor(x => x.ImagePath)
            .NotEmpty().WithMessage("Image path is required.")
            .MaximumLength(500).WithMessage("Image path must not exceed 500 characters.")
            .Must(path => BeValidRoomImagePath(path, isThumbnail: false))
            .WithMessage($"Image path must be a relative .webp path under {allowedPrefixesLabel}.");

        RuleFor(x => x.ThumbnailPath)
            .NotEmpty().WithMessage("Thumbnail path is required.")
            .MaximumLength(500).WithMessage("Thumbnail path must not exceed 500 characters.")
            .Must(path => BeValidRoomImagePath(path, isThumbnail: true))
            .WithMessage($"Thumbnail path must be a relative _thumb.webp path under {allowedPrefixesLabel}.");

        RuleFor(x => x.Caption)
            .MaximumLength(255).WithMessage("Caption must not exceed 255 characters.");

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0).WithMessage("Display order must be zero or greater.");
    }

    private bool BeValidRoomImagePath(string? path, bool isThumbnail) =>
        ImagePathValidatorHelper.IsStrictStoredWebpPath(path, isThumbnail, _allowedPrefixes);
}
