using System.Diagnostics.CodeAnalysis;

namespace KostFinder.Application.DTOs.Reviews;

/// <summary>
///     A review as the public kost page sees it: the ratings, the comment and the photos, without the
///     reviewer's account details.
/// </summary>
[SuppressMessage("ReSharper", "UnusedAutoPropertyAccessor.Global")]
public record PublicReviewDto
{
    public Guid Id { get; init; }
    public string UserName { get; init; } = string.Empty;
    public int Rating { get; init; }
    public int? CleanlinessRating { get; init; }
    public int? SafetyRating { get; init; }
    public string Comment { get; init; } = string.Empty;
    public IReadOnlyList<ReviewImageDto> Images { get; init; } = [];
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}
