using FluentValidation;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Reviews;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Services;

public class ReviewService(
    IReviewRepository reviewRepository,
    IValidator<CreateReviewRequestDto> createValidator,
    ICurrentUserService currentUserService) : IReviewService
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

    public async Task<ServiceResult<ReviewDto>> CreateReviewAsync(
        CreateReviewRequestDto request,
        CancellationToken cancellationToken = default,
        string? idempotencyKey = null)
    {
        const int MaxIdempotencyKeyLength = 64;

        ArgumentNullException.ThrowIfNull(request);

        var validationResult = await createValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return ServiceResult<ReviewDto>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                validationResult.Errors.Select(error => error.ErrorMessage).Distinct());
        }

        var key = string.IsNullOrWhiteSpace(idempotencyKey) ? null : idempotencyKey.Trim();
        if (key is { Length: > MaxIdempotencyKeyLength })
        {
            return ServiceResult<ReviewDto>.Failure(
                $"Idempotency key must not exceed {MaxIdempotencyKeyLength} characters.",
                ServiceErrorType.Validation);
        }

        if (currentUserService.UserId is not { } userId)
        {
            return ServiceResult<ReviewDto>.Failure(
                "Authentication is required to create a review.",
                ServiceErrorType.Unauthorized);
        }

        if (key is not null)
        {
            var replayed = await reviewRepository.GetByIdempotencyKeyAsync(userId, key, cancellationToken);
            if (replayed is not null)
            {
                return ServiceResult<ReviewDto>.Success(
                    replayed,
                    "Review already created for this idempotency key.");
            }
        }

        if (!await reviewRepository.KostExistsAsync(request.KostId, cancellationToken))
        {
            return ServiceResult<ReviewDto>.Failure(
                $"Kost with id '{request.KostId}' was not found.",
                ServiceErrorType.NotFound);
        }

        var review = new Review
        {
            Id = Guid.NewGuid(),
            KostId = request.KostId,
            UserId = userId,
            Rating = request.Rating,
            CleanlinessRating = request.CleanlinessRating,
            SafetyRating = request.SafetyRating,
            Comment = request.Comment.Trim(),
            CreatedAt = DateTime.UtcNow,
            IdempotencyKey = key
        };

        foreach (var image in request.Images)
        {
            review.Images.Add(new ReviewImage
            {
                Id = Guid.NewGuid(),
                ReviewId = review.Id,
                ImagePath = image.ImagePath.Trim(),
                ThumbnailPath = image.ThumbnailPath.Trim(),
                Caption = image.Caption.Trim()
            });
        }

        if (!await reviewRepository.TryAddAsync(review, cancellationToken))
        {
            var winner = key is null
                ? null
                : await reviewRepository.GetByIdempotencyKeyAsync(userId, key, cancellationToken);

            return winner is not null
                ? ServiceResult<ReviewDto>.Success(
                    winner,
                    "Review already created for this idempotency key.")
                : ServiceResult<ReviewDto>.Failure(
                    "The review could not be created.",
                    ServiceErrorType.Conflict);
        }

        var created = await reviewRepository.GetReviewDtoAsync(review.Id, cancellationToken);
        if (created is null)
        {
            return ServiceResult<ReviewDto>.Failure(
                "The review was created but could not be read back.",
                ServiceErrorType.NotFound);
        }

        return ServiceResult<ReviewDto>.Success(created, "Review created successfully.");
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
