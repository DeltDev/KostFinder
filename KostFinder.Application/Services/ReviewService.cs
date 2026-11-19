using FluentValidation;
using KostFinder.Application.Common.Helpers;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Reviews;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Application.Validators.Reviews;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Services;

public class ReviewService(
    IReviewRepository reviewRepository,
    IFileStorageService fileStorageService,
    IValidator<CreateReviewRequestDto> createValidator,
    IValidator<UpdateReviewRequestDto> updateValidator,
    ICurrentUserService currentUserService) : IReviewService
{
    private const string ReviewImageStorageCategory = "reviews";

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

    public async Task<ServiceResult<ReviewDto>> GetReviewAsync(
        Guid id,
        Guid? callerId = null,
        CancellationToken cancellationToken = default)
    {
        var review = await reviewRepository.GetReviewDtoAsync(id, cancellationToken);

        // Staff read every review. Anyone else reads the review they wrote or one left on a kost they own;
        // every other review answers exactly like a missing one, so the endpoint never discloses which
        // reviews exist elsewhere.
        if (review is null
            || (callerId is not null && review.UserId != callerId && review.KostOwnerId != callerId))
        {
            return ServiceResult<ReviewDto>.Failure(
                $"Review with id '{id}' was not found.",
                ServiceErrorType.NotFound);
        }

        return ServiceResult<ReviewDto>.Success(review);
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

        var kost = await reviewRepository.GetKostAsync(request.KostId, cancellationToken);
        if (kost is null || !KostVisibilityHelper.CanView(kost, currentUserService))
        {
            // A kost the caller cannot see answers exactly like a missing one, so private
            // properties are not disclosed by the status code.
            return ServiceResult<ReviewDto>.Failure(
                $"Kost with id '{request.KostId}' was not found.",
                ServiceErrorType.NotFound);
        }

        var missingImage = await FindMissingImageAsync(request.Images, cancellationToken);
        if (missingImage is not null)
        {
            return ServiceResult<ReviewDto>.Failure(
                $"The image '{missingImage}' has not been uploaded or no longer exists.",
                ServiceErrorType.Validation);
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

    public async Task<ServiceResult<ReviewDto>> UpdateReviewAsync(
        Guid id,
        UpdateReviewRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var validationResult = await updateValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return ServiceResult<ReviewDto>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                validationResult.Errors.Select(error => error.ErrorMessage).Distinct());
        }

        if (currentUserService.UserId is not { } userId)
        {
            return ServiceResult<ReviewDto>.Failure(
                "Authentication is required to edit a review.",
                ServiceErrorType.Unauthorized);
        }

        var review = await reviewRepository.GetForUpdateAsync(id, cancellationToken);
        if (review is null)
        {
            return ServiceResult<ReviewDto>.Failure(
                $"Review with id '{id}' was not found.",
                ServiceErrorType.NotFound);
        }

        if (review.UserId != userId)
        {
            return ServiceResult<ReviewDto>.Failure(
                "Only the author can edit this review.",
                ServiceErrorType.Forbidden);
        }

        var missingImage = await FindMissingImageAsync(request.Images, cancellationToken);
        if (missingImage is not null)
        {
            return ServiceResult<ReviewDto>.Failure(
                $"The image '{missingImage}' has not been uploaded or no longer exists.",
                ServiceErrorType.Validation);
        }

        review.Rating = request.Rating;
        review.CleanlinessRating = request.CleanlinessRating;
        review.SafetyRating = request.SafetyRating;
        review.Comment = request.Comment.Trim();

        var removedImageFiles = new List<string>();
        ReconcileImages(review, request.Images, removedImageFiles);

        await reviewRepository.UpdateAsync(review, cancellationToken);

        // The rows are gone, so drop the files no stored photo points at any more. Deleting the files is best
        // effort and runs after the save: a photo the caller also attached to another review keeps its files,
        // and a filesystem failure never rolls back a review that is already stored.
        if (removedImageFiles.Count > 0)
        {
            var stillReferenced = await reviewRepository.GetStillReferencedImagePathsAsync(
                removedImageFiles,
                cancellationToken);

            var orphaned = removedImageFiles
                .Except(stillReferenced, StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (orphaned.Count > 0)
            {
                await fileStorageService.DeleteStoredFilesAsync(orphaned, cancellationToken);
            }
        }

        var updated = await reviewRepository.GetReviewDtoAsync(review.Id, cancellationToken);
        if (updated is null)
        {
            return ServiceResult<ReviewDto>.Failure(
                "The review was updated but could not be read back.",
                ServiceErrorType.NotFound);
        }

        return ServiceResult<ReviewDto>.Success(updated, "Review updated successfully.");
    }

    public async Task<ServiceResult<bool>> DeleteReviewAsync(
        Guid id,
        Guid? callerId = null,
        CancellationToken cancellationToken = default)
    {
        var review = await reviewRepository.GetByIdAsync(id, cancellationToken);
        if (review is null)
        {
            return ServiceResult<bool>.Failure(
                $"Review with id '{id}' was not found.",
                ServiceErrorType.NotFound);
        }

        // Staff delete any review; a reviewer only deletes the reviews they wrote.
        if (callerId is not null && review.UserId != callerId)
        {
            return ServiceResult<bool>.Failure(
                "Only the author can delete this review.",
                ServiceErrorType.Forbidden);
        }

        await reviewRepository.DeleteAsync(review, cancellationToken);

        return ServiceResult<bool>.Success(true);
    }

    /// <summary>
    ///     Aligns the stored photos with the requested ones: captions are updated in place, photos the request
    ///     left out are removed, and photos the review does not have yet are added. The files of the removed
    ///     photos are collected so they can be deleted once the rows are gone.
    /// </summary>
    private static void ReconcileImages(
        Review review,
        IReadOnlyList<CreateReviewImageDto> images,
        ICollection<string> removedImageFiles)
    {
        var requested = images.ToDictionary(
            image => image.ImagePath.Trim(),
            image => image,
            StringComparer.OrdinalIgnoreCase);

        foreach (var existing in review.Images.ToList())
        {
            if (requested.TryGetValue(existing.ImagePath, out var image))
            {
                // A different thumbnail leaves the old file behind unless it is deleted with the row.
                if (!string.Equals(
                        existing.ThumbnailPath,
                        image.ThumbnailPath.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                {
                    removedImageFiles.Add(existing.ThumbnailPath);
                }

                existing.ThumbnailPath = image.ThumbnailPath.Trim();
                existing.Caption = image.Caption.Trim();
                requested.Remove(existing.ImagePath);
            }
            else
            {
                removedImageFiles.Add(existing.ImagePath);
                removedImageFiles.Add(existing.ThumbnailPath);
                review.Images.Remove(existing);
            }
        }

        foreach (var image in requested.Values)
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
    }

    /// <summary>
    ///     Returns the first review image or thumbnail that the client referenced but that is not in storage.
    /// </summary>
    private async Task<string?> FindMissingImageAsync(
        IReadOnlyList<CreateReviewImageDto> images,
        CancellationToken cancellationToken)
    {
        foreach (var image in images)
        {
            var imageName = ImagePathValidatorHelper.ExtractStrictStoredWebpFileName(
                image.ImagePath,
                CreateReviewImageDtoValidator.TempReviewImagesPrefix);
            var thumbnailName = ImagePathValidatorHelper.ExtractStrictStoredWebpFileName(
                image.ThumbnailPath,
                CreateReviewImageDtoValidator.TempReviewImagesPrefix);

            if (imageName is null || thumbnailName is null)
            {
                return image.ImagePath;
            }

            if (!await fileStorageService.ImageExistsAsync(ReviewImageStorageCategory, imageName, cancellationToken))
            {
                return image.ImagePath;
            }

            if (!await fileStorageService.ImageExistsAsync(ReviewImageStorageCategory, thumbnailName, cancellationToken))
            {
                return image.ThumbnailPath;
            }
        }

        return null;
    }
}
