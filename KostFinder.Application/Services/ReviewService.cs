using FluentValidation;
using KostFinder.Application.Common.Helpers;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Files;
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
    IValidator<ReviewQueryDto> queryValidator,
    IValidator<KostReviewQueryDto> kostQueryValidator,
    ICurrentUserService currentUserService) : IReviewService
{
    private const string ReviewImageStorageCategory = "reviews";

    public async Task<ServiceResult<PagedResult<ReviewDto>>> GetReviewsAsync(
        ReviewQueryDto query,
        Guid? ownerId = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var validationResult = await queryValidator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
            return ServiceResult<PagedResult<ReviewDto>>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct()
            );

        var page = await reviewRepository.GetPagedAsync(query, ownerId, cancellationToken);

        return ServiceResult<PagedResult<ReviewDto>>.Success(page);
    }

    public async Task<ServiceResult<PagedResult<PublicReviewDto>>> GetKostReviewsAsync(
        Guid kostId,
        KostReviewQueryDto query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var validationResult = await kostQueryValidator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
            return ServiceResult<PagedResult<PublicReviewDto>>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct()
            );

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

        var missingImage = await FindMissingImageAsync(request.Images, [], cancellationToken);
        if (missingImage is not null)
        {
            return ServiceResult<ReviewDto>.Failure(
                $"The image '{missingImage}' has not been uploaded or no longer exists.",
                ServiceErrorType.Validation);
        }

        var promotionResult = await PromoteImagesAsync(request.Images, cancellationToken);
        if (!promotionResult.IsSuccess)
        {
            return ServiceResult<ReviewDto>.Failure(
                promotionResult.Message ?? "The photos could not be stored.",
                promotionResult.ErrorType,
                promotionResult.Errors);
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

        foreach (var image in promotionResult.Data!)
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

        bool added;
        try
        {
            added = await reviewRepository.TryAddAsync(review, cancellationToken);
        }
        catch
        {
            // The row never reached the database, so the promoted files belong back in temp staging.
            await RestorePromotedImagesAsync(promotionResult.Data!, cancellationToken);
            throw;
        }

        if (!added)
        {
            // The insert lost, so nothing points at the promoted photos: they belong back in temp staging so
            // the caller can retry with the same uploads.
            await RestorePromotedImagesAsync(promotionResult.Data!, cancellationToken);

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

        // Only photos the review does not have yet are fresh uploads to move out of temp staging; a photo it
        // already stores keeps the permanent paths it was saved with.
        var (keptImages, addedImages) = SplitImagesByStoredPath(review, request.Images);

        // A photo the review does not have yet has to be a fresh upload: accepting a permanent path would let
        // the caller attach a file another review already stores, and nothing proves they uploaded it.
        var foreignImage = FindNonTempImage(addedImages);
        if (foreignImage is not null)
        {
            return ServiceResult<ReviewDto>.Failure(
                $"The photo '{foreignImage}' is not a new upload. A photo added to a review must be uploaded "
                + $"to '{CreateReviewImageDtoValidator.TempReviewImagesPrefix}' first.",
                ServiceErrorType.Validation);
        }

        var missingImage = await FindMissingImageAsync(
            [.. keptImages, .. addedImages],
            review.Images,
            cancellationToken);
        if (missingImage is not null)
        {
            return ServiceResult<ReviewDto>.Failure(
                $"The image '{missingImage}' has not been uploaded or no longer exists.",
                ServiceErrorType.Validation);
        }

        var promotionResult = await PromoteImagesAsync(addedImages, cancellationToken);
        if (!promotionResult.IsSuccess)
        {
            return ServiceResult<ReviewDto>.Failure(
                promotionResult.Message ?? "The photos could not be stored.",
                promotionResult.ErrorType,
                promotionResult.Errors);
        }

        review.Rating = request.Rating;
        review.CleanlinessRating = request.CleanlinessRating;
        review.SafetyRating = request.SafetyRating;
        review.Comment = request.Comment.Trim();
        review.UpdatedAt = DateTime.UtcNow;

        var removedImageFiles = new List<string>();
        ReconcileImages(
            review,
            [.. keptImages, .. promotionResult.Data!],
            removedImageFiles);

        try
        {
            await reviewRepository.UpdateAsync(review, cancellationToken);
        }
        catch
        {
            // The rows never reached the database, so the promoted files are orphans and a retry would fail on
            // uploads that are no longer in temp staging. Moving them back leaves storage and the database as
            // they were before the edit.
            await RestorePromotedImagesAsync(promotionResult.Data!, cancellationToken);
            throw;
        }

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

    public async Task<ServiceResult<PagedResult<ReviewDto>>> GetReviewsOwnedBySelfAsync(
        Guid selfId,
        ReviewQueryDto query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var validationResult = await queryValidator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
            return ServiceResult<PagedResult<ReviewDto>>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct()
            );

        var page = await reviewRepository.GetPagedSelfAsync(selfId, query, cancellationToken);

        return ServiceResult<PagedResult<ReviewDto>>.Success(page);
    }

    /// <summary>
    ///     Splits the requested photos into the ones the review already stores, which keep their rows and paths,
    ///     and the ones it does not have yet, which are fresh uploads still sitting in temp staging.
    /// </summary>
    private static (IReadOnlyList<CreateReviewImageDto> Kept, IReadOnlyList<CreateReviewImageDto> Added)
        SplitImagesByStoredPath(Review review, IReadOnlyList<CreateReviewImageDto> images)
    {
        var storedByPath = review.Images.ToDictionary(
            image => image.ImagePath,
            StringComparer.OrdinalIgnoreCase);

        var kept = new List<CreateReviewImageDto>(images.Count);
        var added = new List<CreateReviewImageDto>();

        foreach (var image in images)
        {
            if (storedByPath.TryGetValue(image.ImagePath.Trim(), out var stored))
            {
                kept.Add(new CreateReviewImageDto
                {
                    ImagePath = stored.ImagePath,
                    ThumbnailPath = stored.ThumbnailPath,
                    Caption = image.Caption
                });
            }
            else
            {
                added.Add(image);
            }
        }

        return (kept, added);
    }

    /// <summary>
    ///     Moves freshly uploaded photos out of `/images/temp/reviews/` into permanent storage, so the temp cleanup
    ///     cannot delete a file a review already points at. Only new photos are promoted; a photo the review
    ///     already stores never reaches this method.
    /// </summary>
    private Task<ServiceResult<IReadOnlyList<CreateReviewImageDto>>> PromoteImagesAsync(
        IReadOnlyList<CreateReviewImageDto> images,
        CancellationToken cancellationToken) =>
        ImagePromotionHelper.PromoteAsync(
            fileStorageService,
            ReviewImageStorageCategory,
            images,
            image => new ImagePathPairDto(image.ImagePath.Trim(), image.ThumbnailPath.Trim()),
            (image, promoted) => new CreateReviewImageDto
            {
                ImagePath = promoted.ImagePath,
                ThumbnailPath = promoted.ThumbnailPath,
                Caption = image.Caption
            },
            cancellationToken);

    /// <summary>
    ///     Returns the first path of a photo the review does not have yet that is not a fresh upload under
    ///     temporary review staging, so a permanent file cannot be attached by reference.
    /// </summary>
    private static string? FindNonTempImage(IReadOnlyList<CreateReviewImageDto> images)
    {
        foreach (var image in images)
        {
            if (ImagePathValidatorHelper.ExtractStrictStoredWebpFileName(
                    image.ImagePath,
                    CreateReviewImageDtoValidator.TempReviewImagesPrefix,
                    requireThumbnail: false) is null)
            {
                return image.ImagePath;
            }

            if (ImagePathValidatorHelper.ExtractStrictStoredWebpFileName(
                    image.ThumbnailPath,
                    CreateReviewImageDtoValidator.TempReviewImagesPrefix,
                    requireThumbnail: true) is null)
            {
                return image.ThumbnailPath;
            }
        }

        return null;
    }

    /// <summary>
    ///     Moves the files of photos promoted for this edit back into temporary staging after the save failed,
    ///     so the retry finds the same uploads and no permanent file is orphaned. Restoring is best effort: the
    ///     save failure is what the caller needs to see.
    /// </summary>
    private async Task RestorePromotedImagesAsync(
        IReadOnlyList<CreateReviewImageDto> promotedImages,
        CancellationToken cancellationToken)
    {
        if (promotedImages.Count == 0)
        {
            return;
        }

        var promotedFiles = promotedImages
            .SelectMany(image => new[] { image.ImagePath, image.ThumbnailPath })
            .ToList();

        // The token is deliberately not passed on: a cancelled save still has to undo its promotion.
        await fileStorageService.RestoreTempImagesAsync(
            ReviewImageStorageCategory,
            promotedFiles,
            CancellationToken.None);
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
    ///     Returns the first image or thumbnail path that the client referenced but that is not in storage.
    ///     Paths the review already stores are trusted as they are: their files were checked when the photo was
    ///     attached, and demanding them again would make an edit impossible once storage is pruned or moved, even
    ///     though the photo itself is still on the review.
    /// </summary>
    private async Task<string?> FindMissingImageAsync(
        IReadOnlyList<CreateReviewImageDto> images,
        IEnumerable<ReviewImage> storedImages,
        CancellationToken cancellationToken)
    {
        var storedImagePaths = storedImages
            .Select(image => image.ImagePath)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var storedThumbnailPaths = storedImages
            .Select(image => image.ThumbnailPath)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var image in images)
        {
            var imagePath = image.ImagePath.Trim();
            if (!storedImagePaths.Contains(imagePath)
                && !await IsStoredWebpAsync(imagePath, cancellationToken))
            {
                return image.ImagePath;
            }

            var thumbnailPath = image.ThumbnailPath.Trim();
            if (!storedThumbnailPaths.Contains(thumbnailPath)
                && !await IsStoredWebpAsync(thumbnailPath, cancellationToken))
            {
                return image.ThumbnailPath;
            }
        }

        return null;
    }

    /// <summary>Whether the path names a stored `.webp` file, either an image or its `_thumb.webp` thumbnail.</summary>
    private async Task<bool> IsStoredWebpAsync(string path, CancellationToken cancellationToken)
    {
        var fileName = ImagePathValidatorHelper.ExtractStrictStoredWebpFileName(
            path,
            CreateReviewImageDtoValidator.TempReviewImagesPrefix);

        return fileName is not null
            && await fileStorageService.ImageExistsAsync(
                ReviewImageStorageCategory,
                fileName,
                cancellationToken);
    }
}
