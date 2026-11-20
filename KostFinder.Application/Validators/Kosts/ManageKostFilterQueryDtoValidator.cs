using FluentValidation;
using KostFinder.Application.DTOs.Kosts;

namespace KostFinder.Application.Validators.Kosts;

public class ManageKostFilterQueryDtoValidator : AbstractValidator<ManageKostFilterQueryDto>
{
    private static readonly HashSet<string> AllowedSortByValues =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "newest",
            "oldest",
            "name_asc",
            "name_desc",
            "price_asc",
            "price_desc",
            "available_rooms_desc"
        };

    public ManageKostFilterQueryDtoValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage("Page number must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 1000).WithMessage("Page size must be between 1 and 1000.");

        RuleFor(x => x.SearchTerm)
            .MaximumLength(255).WithMessage("Search term must not exceed 255 characters.")
            .When(x => x.SearchTerm is not null);

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Publication status is invalid.")
            .When(x => x.Status.HasValue);

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Kost type is invalid.")
            .When(x => x.Type.HasValue);

        RuleFor(x => x.OfficeId)
            .NotEqual(Guid.Empty).WithMessage("Office ID cannot be empty.")
            .When(x => x.OfficeId.HasValue);

        RuleFor(x => x.SortBy)
            .Must(sort => AllowedSortByValues.Contains(sort!.Trim()))
            .WithMessage(
                "SortBy must be one of: newest, oldest, name_asc, name_desc, price_asc, price_desc, available_rooms_desc.")
            .When(x => !string.IsNullOrWhiteSpace(x.SortBy));
    }
}