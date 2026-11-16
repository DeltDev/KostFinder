using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Reviews;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;

namespace KostFinder.Infrastructure.Services;

public class ReviewService(IReviewRepository reviewRepository) : IReviewService
{
    public async Task<ServiceResult<PagedResult<ReviewDto>>> GetReviewsAsync(
        ReviewQueryDto query,
        Guid? ownerId = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var page = await reviewRepository.GetPagedAsync(query, ownerId, cancellationToken);

        return ServiceResult<PagedResult<ReviewDto>>.Success(page);
    }

    public async Task<ServiceResult<PagedResult<PublicReviewDto>>> GetKostReviewsAsync(
        Guid kostId,
        KostReviewQueryDto query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (!await reviewRepository.KostExistsAsync(kostId, cancellationToken))
        {
            return ServiceResult<PagedResult<PublicReviewDto>>.Failure(
                $"Kost with id '{kostId}' was not found.",
                ServiceErrorType.NotFound);
        }

        var page = await reviewRepository.GetKostReviewsAsync(kostId, query, cancellationToken);

        return ServiceResult<PagedResult<PublicReviewDto>>.Success(page);
    }

    public async Task<ServiceResult<bool>> DeleteReviewAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var review = await reviewRepository.GetByIdAsync(id, cancellationToken);
        if (review is null)
        {
            return ServiceResult<bool>.Failure(
                $"Review with id '{id}' was not found.",
                ServiceErrorType.NotFound);
        }

        await reviewRepository.DeleteAsync(review, cancellationToken);

        return ServiceResult<bool>.Success(true);
    }
}
