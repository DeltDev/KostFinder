using FluentValidation;
using KostFinder.Application.DTOs.Kosts;

namespace KostFinder.Application.Validators.Kosts;

public class CreateKostImageDtoValidator : AbstractValidator<CreateKostImageDto>
{
    private const string ImagesPrefix = "/images/";

    public CreateKostImageDtoValidator()
    {
        RuleFor(x => x.ImagePath)
            .NotEmpty().WithMessage("Image path is required.")
            .MaximumLength(500).WithMessage("Image path must not exceed 500 characters.")
            .Must(BeValidImagePath).WithMessage("Image path must be a relative path under /images/.");

        RuleFor(x => x.ThumbnailPath)
            .NotEmpty().WithMessage("Thumbnail path is required.")
            .MaximumLength(500).WithMessage("Thumbnail path must not exceed 500 characters.")
            .Must(BeValidImagePath).WithMessage("Thumbnail path must be a relative path under /images/.");

        RuleFor(x => x.Caption)
            .NotNull().WithMessage("Caption cannot be null.")
            .MaximumLength(255).WithMessage("Caption must not exceed 255 characters.");

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0).WithMessage("Display order must be zero or greater.");
    }

    private static bool BeValidImagePath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return false;
        }

        var trimmed = path.Trim();
        return trimmed.StartsWith(ImagesPrefix, StringComparison.OrdinalIgnoreCase)
            && !trimmed.Contains("..", StringComparison.Ordinal);
    }
}
