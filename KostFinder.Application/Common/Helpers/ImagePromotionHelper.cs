using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Files;
using KostFinder.Application.Interfaces.Services;

namespace KostFinder.Application.Common.Helpers;

/// <summary>
/// Coordinates promoting temporary image uploads to permanent storage for image DTO collections.
/// </summary>
internal static class ImagePromotionHelper
{
    internal static async Task<ServiceResult<IReadOnlyList<TImage>>> PromoteAsync<TImage>(
        IFileStorageService fileStorageService,
        string category,
        IReadOnlyList<TImage> images,
        Func<TImage, ImagePathPairDto> getPaths,
        Func<TImage, ImagePathPairDto, TImage> withPromotedPaths,
        CancellationToken cancellationToken)
    {
        if (images.Count == 0)
        {
            return ServiceResult<IReadOnlyList<TImage>>.Success(images);
        }

        var pathPairs = images.Select(getPaths).ToList();
        var promotionResult = await fileStorageService.PromoteTempImagesAsync(
            category,
            pathPairs,
            cancellationToken);
        if (!promotionResult.IsSuccess)
        {
            return ServiceResult<IReadOnlyList<TImage>>.Failure(
                promotionResult.Message ?? "Failed to promote images.",
                promotionResult.ErrorType,
                promotionResult.Errors);
        }

        var promotedImages = images
            .Zip(promotionResult.Data!, withPromotedPaths)
            .ToList();

        return ServiceResult<IReadOnlyList<TImage>>.Success(promotedImages);
    }

    /// <summary>
    ///     Moves the files of images promoted for a write back into temporary staging after that write failed,
    ///     so a retry finds the same uploads and no permanent file is orphaned. Restoring is best effort: the
    ///     caller is already reporting the failure that made the write fail.
    /// </summary>
    internal static async Task RestoreAsync<TImage>(
        IFileStorageService fileStorageService,
        string category,
        IReadOnlyList<TImage> promotedImages,
        Func<TImage, ImagePathPairDto> getPaths)
    {
        if (promotedImages.Count == 0)
        {
            return;
        }

        var promotedFiles = promotedImages
            .SelectMany(image =>
            {
                var paths = getPaths(image);
                return new[] { paths.ImagePath, paths.ThumbnailPath };
            })
            .ToList();

        // A cancelled request still has to undo its promotion.
        await fileStorageService.RestoreTempImagesAsync(category, promotedFiles, CancellationToken.None);
    }
}

