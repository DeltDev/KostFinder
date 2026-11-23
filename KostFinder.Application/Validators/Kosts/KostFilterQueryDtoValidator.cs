using FluentValidation;
using KostFinder.Application.Common.Helpers;
using KostFinder.Application.DTOs.Kosts;

namespace KostFinder.Application.Validators.Kosts;

public class KostFilterQueryDtoValidator : AbstractValidator<KostFilterQueryDto>
{
    private static readonly HashSet<string> AllowedSortByValues =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "distance",
            "price",
            "createdAt",
            "newest"
        };

    private static readonly HashSet<string> AllowedSortDirectionValues =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "asc",
            "desc"
        };

    public KostFilterQueryDtoValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage("Page number must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 1000).WithMessage("Page size must be between 1 and 1000.");

        RuleFor(x => x.SearchTerm)
            .MaximumLength(255).WithMessage("Search term must not exceed 255 characters.")
            .When(x => x.SearchTerm is not null);

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Kost type is invalid.")
            .When(x => x.Type.HasValue);

        RuleFor(x => x.MinPrice)
            .GreaterThanOrEqualTo(0m).WithMessage("Minimum price cannot be negative.")
            .When(x => x.MinPrice.HasValue);

        RuleFor(x => x.MaxPrice)
            .GreaterThanOrEqualTo(0m).WithMessage("Maximum price cannot be negative.")
            .When(x => x.MaxPrice.HasValue);

        RuleFor(x => x.MinPrice)
            .LessThanOrEqualTo(x => x.MaxPrice!.Value)
            .WithMessage("Minimum price cannot exceed maximum price.")
            .When(x => x.MinPrice.HasValue && x.MaxPrice.HasValue);

        RuleFor(x => x.MaxDistanceKm)
            .GreaterThan(0).WithMessage("Maximum distance must be greater than zero.")
            .When(x => x.MaxDistanceKm.HasValue);

        RuleFor(x => x.OfficeId)
            .NotEqual(Guid.Empty).WithMessage("Office ID cannot be empty.")
            .When(x => x.OfficeId.HasValue);

        RuleFor(x => x.FacilityIds)
            .Must(raw => FacilityIdsParser.TryParse(raw, out _))
            .WithMessage("Facility IDs must be a comma-separated list of positive integers (e.g., 1,2).")
            .When(x => !string.IsNullOrWhiteSpace(x.FacilityIds));

        RuleFor(x => x.SortBy)
            .Must(sort => AllowedSortByValues.Contains(sort!.Trim()))
            .WithMessage("SortBy must be one of: distance, price, createdAt, newest.")
            .When(x => !string.IsNullOrWhiteSpace(x.SortBy));

        RuleFor(x => x.SortDirection)
            .Must(dir => AllowedSortDirectionValues.Contains(dir!.Trim()))
            .WithMessage("SortDirection must be either ASC or DESC.")
            .When(x => !string.IsNullOrWhiteSpace(x.SortDirection));
    }
}