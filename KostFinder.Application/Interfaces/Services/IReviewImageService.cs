using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Files;
using KostFinder.Application.DTOs.Reviews;

namespace KostFinder.Application.Interfaces.Services;

public interface IReviewImageService
{
    /// <summary>
    /// Attaches an already uploaded photo to a review: promotes the temporary upload to permanent
    /// storage and writes the matching ReviewImages row.
    /// </summary>
    /// <param name="reviewId">Review that owns the photo.</param>
    /// <param name="paths">Temporary image and thumbnail paths returned by the upload endpoint.</param>
    /// <param name="caption">Optional caption, trimmed and capped at 255 characters.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <returns>
    /// A successful result holding the persisted image, or a failure result when the caller is not
    /// allowed to attach photos to that review, the review is missing, the caption is too long, or the
    /// files cannot be promoted.
    /// </returns>
    Task<ServiceResult<ReviewImageDto>> AttachAsync(
        Guid reviewId,
        ImagePathPairDto paths,
        string? caption,
        CancellationToken cancellationToken = default);
}
