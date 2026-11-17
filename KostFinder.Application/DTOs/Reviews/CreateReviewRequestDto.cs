namespace KostFinder.Application.DTOs.Reviews;

/// <summary>
///     A review to create for a kost, including the captions of the photos the reviewer uploaded beforehand.
/// </summary>
public record CreateReviewRequestDto
{
    public Guid KostId { get; init; }
    public int Rating { get; init; }
    public int? CleanlinessRating { get; init; }
    public int? SafetyRating { get; init; }
    public string Comment { get; init; } = string.Empty;
    public IReadOnlyList<CreateReviewImageDto> Images { get; init; } = [];
}
