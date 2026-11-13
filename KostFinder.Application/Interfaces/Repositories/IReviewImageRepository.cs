using KostFinder.Domain.Models;

namespace KostFinder.Application.Interfaces.Repositories;

public interface IReviewImageRepository
{
    /// <summary>
    /// Loads the review an image is being attached to, or <c>null</c> when it does not exist.
    /// </summary>
    Task<Review?> GetReviewAsync(Guid reviewId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Persists the review image row.
    /// </summary>
    Task AddAsync(ReviewImage image, CancellationToken cancellationToken = default);
}
