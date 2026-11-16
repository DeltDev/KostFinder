namespace KostFinder.Application.DTOs.Reviews;

/// <summary>
///     Query parameters of the moderation review listing: free-text search, rating and kost filters and the page.
/// </summary>
public class ReviewQueryDto
{
    /// <summary>
    ///     Number of reviews returned per page. Fixed so every page of the moderation table has the same size.
    /// </summary>
    public const int PageSize = 5;

    /// <summary>
    ///     Free-text search over the reviewer's name and email, the kost name and the comment, case-insensitive
    ///     and trimmed. Null, empty or whitespace returns every review.
    /// </summary>
    public string? SearchTerm { get; init; }

    /// <summary>
    ///     Only return the reviews of this kost. Null returns every kost.
    /// </summary>
    public Guid? KostId { get; init; }

    /// <summary>
    ///     Only return the reviews with exactly this star rating (1-5). Null returns every rating.
    /// </summary>
    public int? Rating { get; init; }

    /// <summary>
    ///     Only return the reviews rated at most this many stars, used by the "low rating" filter. Null applies
    ///     no ceiling.
    /// </summary>
    public int? MaxRating { get; init; }

    /// <summary>
    ///     One-based page number. Values below 1 are treated as the first page.
    /// </summary>
    public int PageNumber { get; init; } = 1;
}
