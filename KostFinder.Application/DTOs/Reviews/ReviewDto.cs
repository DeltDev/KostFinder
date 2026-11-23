namespace KostFinder.Application.DTOs.Reviews;

/// <summary>
///     A review as the moderation screen sees it, with the reviewer's account details and the kost it targets.
/// </summary>
public record ReviewDto
{
    public Guid Id { get; init; }
    public Guid KostId { get; init; }
    public string KostName { get; init; } = string.Empty;
    public Guid? KostOwnerId { get; init; }
    public Guid UserId { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string UserEmail { get; init; } = string.Empty;
    public int Rating { get; init; }
    public int? CleanlinessRating { get; init; }
    public int? SafetyRating { get; init; }
    public string Comment { get; init; } = string.Empty;
    public IReadOnlyList<ReviewImageDto> Images { get; init; } = [];
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}
