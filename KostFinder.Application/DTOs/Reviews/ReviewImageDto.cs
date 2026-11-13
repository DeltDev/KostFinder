namespace KostFinder.Application.DTOs.Reviews;

/// <summary>
/// A photo attached to a kost review, as stored in the ReviewImages table.
/// </summary>
/// <param name="Id">Image identifier.</param>
/// <param name="ReviewId">Review the photo belongs to.</param>
/// <param name="ImagePath">Public relative path of the full-sized WebP image.</param>
/// <param name="ThumbnailPath">Public relative path of the generated WebP thumbnail.</param>
/// <param name="Caption">Optional caption; empty when not supplied.</param>
public sealed record ReviewImageDto(
    Guid Id,
    Guid ReviewId,
    string ImagePath,
    string ThumbnailPath,
    string Caption);
