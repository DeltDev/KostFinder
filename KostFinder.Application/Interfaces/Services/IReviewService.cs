using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Reviews;

namespace KostFinder.Application.Interfaces.Services;

public interface IReviewService
{
    Task<ServiceResult<PagedResult<ReviewDto>>> GetReviewsAsync(
        ReviewQueryDto query,
        Guid? ownerId = null,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<PagedResult<PublicReviewDto>>> GetKostReviewsAsync(
        Guid kostId,
        KostReviewQueryDto query,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<ReviewDto>> GetReviewAsync(
        Guid id,
        Guid? callerId = null,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<ReviewDto>> CreateReviewAsync(
        CreateReviewRequestDto request,
        string? idempotencyKey = null,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<ReviewDto>> UpdateReviewAsync(
        Guid id,
        UpdateReviewRequestDto request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> DeleteReviewAsync(
        Guid id,
        Guid? callerId = null,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<PagedResult<ReviewDto>>> GetReviewsOwnedBySelfAsync(
        Guid selfId,
        ReviewQueryDto query,
        CancellationToken cancellationToken = default);
}
