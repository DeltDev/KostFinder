using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Files;
using KostFinder.Application.DTOs.Reviews;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Services;

public class ReviewImageService(
    IReviewImageRepository reviewImageRepository,
    ICurrentUserService currentUserService,
    IFileStorageService fileStorageService
) : IReviewImageService
{
    private const string ReviewImageStorageCategory = "reviews";
    private const int MaxCaptionLength = 255;

    public async Task<ServiceResult<ReviewImageDto>> AttachAsync(
        Guid reviewId,
        ImagePathPairDto paths,
        string? caption,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(paths);

        if (!currentUserService.IsAuthenticated || currentUserService.UserId is null)
        {
            return ServiceResult<ReviewImageDto>.Failure(
                "Authentication is required to attach a review image.",
                ServiceErrorType.Unauthorized);
        }

        var normalizedCaption = (caption ?? string.Empty).Trim();
        if (normalizedCaption.Length > MaxCaptionLength)
        {
            return ServiceResult<ReviewImageDto>.Failure(
                $"Caption must not exceed {MaxCaptionLength} characters.",
                ServiceErrorType.Validation);
        }

        var review = await reviewImageRepository.GetReviewAsync(reviewId, cancellationToken);
        if (review is null)
        {
            return ServiceResult<ReviewImageDto>.Failure(
                $"Review '{reviewId}' was not found.",
                ServiceErrorType.NotFound);
        }

        var isPrivileged = currentUserService.IsInRole(nameof(UserRole.HumanResources))
                           || currentUserService.IsInRole(nameof(UserRole.Admin));
        if (!isPrivileged && review.UserId != currentUserService.UserId.Value)
        {
            return ServiceResult<ReviewImageDto>.Failure(
                "You do not have permission to attach an image to this review.",
                ServiceErrorType.Forbidden);
        }

        var promotion = await fileStorageService.PromoteTempImagesAsync(
            ReviewImageStorageCategory,
            [paths],
            cancellationToken);
        if (!promotion.IsSuccess)
        {
            return ServiceResult<ReviewImageDto>.Failure(
                promotion.Errors,
                promotion.Message,
                promotion.ErrorType);
        }

        var promoted = promotion.Data![0];
        var image = new ReviewImage
        {
            Id = Guid.NewGuid(),
            ReviewId = review.Id,
            ImagePath = promoted.ImagePath,
            ThumbnailPath = promoted.ThumbnailPath,
            Caption = normalizedCaption
        };

        await reviewImageRepository.AddAsync(image, cancellationToken);

        return ServiceResult<ReviewImageDto>.Success(
            new ReviewImageDto(image.Id, image.ReviewId, image.ImagePath, image.ThumbnailPath, image.Caption),
            "Review image attached successfully.");
    }
}
