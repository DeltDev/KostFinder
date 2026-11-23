namespace KostFinder.Application.DTOs.Reviews;

/// <summary>
///     Query parameters of the public per-kost review listing. The kost comes from the route, so the search,
///     the page and the page size are caller-controlled.
/// </summary>
public class KostReviewQueryDto
{
    /// <summary>
    ///     Number of reviews returned per page. Defaults to 25 and cannot exceed 50.
    /// </summary>
    public int PageSize { get; init; } = 25;

    /// <summary>
    ///     Free-text search over the reviewer's name, the kost name and the comment, case-insensitive and trimmed.
    ///     Null, empty or whitespace returns every review of the kost.
    /// </summary>
    public string? SearchTerm { get; init; }

    /// <summary>
    ///     One-based page number. Values below 1 are treated as the first page.
    /// </summary>
    public int PageNumber { get; init; } = 1;
}
