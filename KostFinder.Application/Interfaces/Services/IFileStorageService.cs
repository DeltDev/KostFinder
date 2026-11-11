using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Files;

namespace KostFinder.Application.Interfaces.Services;

public interface IFileStorageService
{
    /// <summary>
    /// Validates an image, converts it to WebP, and persists it to local storage under a unique name with GUId.
    /// </summary>
    /// <returns>
    /// A successful result holding the stored file, or a failure result when the category is unsupported,
    /// the content is empty or not a supported image, or it exceeds the configured maximum size.
    /// </returns>
    Task<ServiceResult<StoredFileDto>> SaveFileAsync(FileUploadRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads an image that was stored as a `.tmp` file and converts it back to WebP so another part of
    /// the system can deliver it.
    /// </summary>
    /// <param name="category">Storage category the image lives in: `kosts` or `rooms`.</param>
    /// <param name="fileName">Public image name, e.g. `{guid}.webp` or `{guid}_thumb.webp`.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <returns>
    /// A successful result holding the WebP bytes, or a failure result when the category is unsupported,
    /// the name is not a stored image name, the file is missing, or it is not a readable WebP file.
    /// </returns>
    Task<ServiceResult<StoredImageDto>> GetImageAsync(
        string category,
        string fileName,
        CancellationToken cancellationToken = default);
}
