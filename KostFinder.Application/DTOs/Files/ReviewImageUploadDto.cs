namespace KostFinder.Application.DTOs.Files;

/// <summary>
/// Result of a review photo upload: the stored files, plus the persisted ReviewImages row when the
/// upload was attached to a review in the same request.
/// </summary>
/// <param name="File">The stored image and its thumbnail, with their temporary public URLs.</param>
/// <param name="ReviewImage">
/// The attached ReviewImages row, or <c>null</c> when the upload was left unattached (no review id).
/// </param>
public sealed record ReviewImageUploadDto(StoredFileDto File, Reviews.ReviewImageDto? ReviewImage);
