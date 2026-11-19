using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Kosts;

public class KostFilterQueryDto
{
    public string? SearchTerm { get; init; }
    public KostType? Type { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public int? MaxDistanceKm { get; init; }
    public Guid? OfficeId { get; init; }
    public string? FacilityIds { get; init; }
    public bool? AvailableOnly { get; init; }
    public string? SortBy { get; init; }
    public string? SortDirection { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 100;
}
