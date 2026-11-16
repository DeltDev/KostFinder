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
}

