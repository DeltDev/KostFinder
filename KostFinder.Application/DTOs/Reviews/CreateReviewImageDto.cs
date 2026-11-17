namespace KostFinder.Application.DTOs.Reviews;

/// <summary>
///     A photo of a review to create: the stored paths returned by the review image upload plus the
///     caption the reviewer wrote for that photo.
/// </summary>
public record CreateReviewImageDto
{
    public string ImagePath { get; init; } = string.Empty;
    public string ThumbnailPath { get; init; } = string.Empty;
    public string Caption { get; init; } = string.Empty;
}
