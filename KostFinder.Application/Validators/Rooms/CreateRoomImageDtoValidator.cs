using FluentValidation;
using KostFinder.Application.Common.Helpers;
using KostFinder.Application.DTOs.Rooms;

namespace KostFinder.Application.Validators.Rooms;

public class CreateRoomImageDtoValidator : AbstractValidator<CreateRoomImageDto>
{
    private const string RoomImagesPrefix = "/images/temp/rooms/";

    public CreateRoomImageDtoValidator()
    {
        RuleFor(x => x.ImagePath)
            .NotEmpty().WithMessage("Image path is required.")
            .MaximumLength(500).WithMessage("Image path must not exceed 500 characters.")
            .Must(BeValidRoomImagePath).WithMessage("Image path must be a relative path under /images/temp/rooms/.");

        RuleFor(x => x.ThumbnailPath)
            .NotEmpty().WithMessage("Thumbnail path is required.")
            .MaximumLength(500).WithMessage("Thumbnail path must not exceed 500 characters.")
            .Must(BeValidRoomImagePath).WithMessage("Thumbnail path must be a relative path under /images/temp/rooms/.");

        RuleFor(x => x.Caption)
            .MaximumLength(255).WithMessage("Caption must not exceed 255 characters.");

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0).WithMessage("Display order must be zero or greater.");
    }

    private static bool BeValidRoomImagePath(string? path) =>
        ImagePathValidatorHelper.HasValidPrefix(path, RoomImagesPrefix);
}
