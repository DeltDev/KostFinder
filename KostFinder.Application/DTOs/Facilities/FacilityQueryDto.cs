using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Facilities;

/// <summary>
///     Query parameters of the facility master data listing: free-text search, optional category and page.
/// </summary>
public class FacilityQueryDto
{
    /// <summary>
    ///     Number of facilities returned per page. Fixed so every page of the catalog has the same size.
    /// </summary>
    public const int PageSize = 5;

    /// <summary>
    ///     Free-text search over the facility name, case-insensitive and trimmed. Null, empty or whitespace
    ///     returns every facility.
    /// </summary>
    public string? SearchTerm { get; init; }

    /// <summary>
    ///     Category to filter by. Null (the frontend's "All categories" option) returns every category.
    /// </summary>
    public FacilityCategory? Category { get; init; }

    /// <summary>
    ///     One-based page number. Values below 1 are treated as the first page.
    /// </summary>
    public int PageNumber { get; init; } = 1;
}
