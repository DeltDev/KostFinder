namespace KostFinder.Application.DTOs.Reviews;

/// <summary>
///     The new content of a review: the ratings and the comment, plus the full list of photos the review should
///     keep with its caption. Photos are matched by <see cref="CreateReviewImageDto.ImagePath"/>: a photo the
///     review already has keeps its row, a listed photo it does not have yet is added, and a stored photo that is
///     left out of the list is removed together with its stored files.
/// </summary>
public record UpdateReviewRequestDto
{
    public int Rating { get; init; }
    public int? CleanlinessRating { get; init; }
    public int? SafetyRating { get; init; }
    public string Comment { get; init; } = string.Empty;
    public IReadOnlyList<CreateReviewImageDto> Images { get; init; } = [];
}
