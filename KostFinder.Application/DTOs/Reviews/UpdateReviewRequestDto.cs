namespace KostFinder.Application.DTOs.Reviews;

/// <summary>
///     The new content of a review: the ratings, the comment and the full list of photos the review should
///     keep, each with its caption. Photos are matched by <see cref="CreateReviewImageDto.ImagePath"/>, so a
///     photo that is re-uploaded over its existing file keeps its row; a listed photo the review does not have
///     yet is added, and a stored photo that is left out of the list is removed.
/// </summary>
public record UpdateReviewRequestDto
{
    public int Rating { get; init; }
    public int? CleanlinessRating { get; init; }
    public int? SafetyRating { get; init; }
    public string Comment { get; init; } = string.Empty;
    public IReadOnlyList<CreateReviewImageDto> Images { get; init; } = [];
}
