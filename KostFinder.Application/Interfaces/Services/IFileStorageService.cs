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
}
