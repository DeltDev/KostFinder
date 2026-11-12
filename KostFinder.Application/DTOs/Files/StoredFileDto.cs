namespace KostFinder.Application.DTOs.Files;

/// <summary>
/// Result of a successful file save. Every upload produces two files: the resized image and a
/// smaller thumbnail of it, both stored as WebP.
/// </summary>
/// <param name="Url">Public, relative URL of the stored image.</param>
/// <param name="FileName">Generated image file name on disk.</param>
/// <param name="SizeBytes">Number of bytes written for the image.</param>
/// <param name="ThumbnailUrl">Public, relative URL of the generated thumbnail.</param>
/// <param name="ThumbnailFileName">Generated thumbnail file name on disk.</param>
/// <param name="ThumbnailSizeBytes">Number of bytes written for the thumbnail.</param>
public sealed record StoredFileDto(
    string Url,
    string FileName,
    long SizeBytes,
    string ThumbnailUrl,
    string ThumbnailFileName,
    long ThumbnailSizeBytes);
