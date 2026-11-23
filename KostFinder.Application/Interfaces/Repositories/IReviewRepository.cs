using KostFinder.Application.Common.Models;
using KostFinder.Application.DTOs.Dashboard;
using KostFinder.Application.DTOs.Reviews;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Interfaces.Repositories;

public interface IReviewRepository
{
    Task<PagedResult<ReviewDto>> GetPagedAsync(
        ReviewQueryDto query,
        Guid? ownerId = null,
        CancellationToken cancellationToken = default);
    Task<PagedResult<ReviewDto>> GetPagedSelfAsync(
        Guid selfId,
        ReviewQueryDto query,
        CancellationToken cancellationToken = default);

    Task<int> CountLowRatedSinceAsync(
        int maxRating,
        DateTime since,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ReviewDto>> GetRecentLowRatedAsync(
        int maxRating,
        DateTime since,
        int limit,
        CancellationToken cancellationToken = default);

    Task<OwnerDashboardReviewStatsDto> GetOwnerReviewStatsAsync(
        Guid ownerId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OwnerDashboardReviewDto>> GetRecentByOwnerAsync(
        Guid ownerId,
        int limit,
        CancellationToken cancellationToken = default);

    Task<PagedResult<PublicReviewDto>> GetKostReviewsAsync(
        Guid kostId,
        KostReviewQueryDto query,
        CancellationToken cancellationToken = default);

    Task<bool> KostExistsAsync(Guid kostId, CancellationToken cancellationToken = default);
    Task<KostProperty?> GetKostAsync(Guid kostId, CancellationToken cancellationToken = default);
    Task<bool> TryAddAsync(Review review, CancellationToken cancellationToken = default);
    Task<ReviewDto?> GetByIdempotencyKeyAsync(
        Guid userId,
        string idempotencyKey,
        CancellationToken cancellationToken = default);
    Task<ReviewDto?> GetReviewDtoAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Returns the subset of <paramref name="imagePaths"/> that a stored review photo row still points at,
    ///     so files are only removed from storage once nothing refers to them.
    /// </summary>
    Task<IReadOnlyCollection<string>> GetStillReferencedImagePathsAsync(
        IReadOnlyCollection<string> imagePaths,
        CancellationToken cancellationToken = default);
    Task<Review?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Review?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpdateAsync(Review review, CancellationToken cancellationToken = default);
    Task DeleteAsync(Review review, CancellationToken cancellationToken = default);
}
