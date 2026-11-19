using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Facilities;

/// <summary>
///     Query parameters of the facility master data listing: free-text search, optional category and page.
/// </summary>
public class FacilityQueryDto
{
    /// <summary>
    ///     Number of facilities returned per page. Defaults to 100, maximum 1000.
    /// </summary>
    public int PageSize { get; init; } = 100;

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
    ///     One-based page number. Must be at least 1.
    /// </summary>
    public int PageNumber { get; init; } = 1;
}
