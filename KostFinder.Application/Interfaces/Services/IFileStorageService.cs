using KostFinder.Application.DTOs.Files;

namespace KostFinder.Application.Interfaces.Services;

public interface IFileStorageService
{
    /// <summary>
    /// Validates an image, converts it to WebP, and persists it to local storage under a unique name.
    /// </summary>
    /// <exception cref="KostFinder.Application.Common.Exceptions.InvalidStorageCategoryException">Category is not supported.</exception>
    /// <exception cref="KostFinder.Application.Common.Exceptions.UnsupportedFileTypeException">Content is empty or not a supported image.</exception>
    /// <exception cref="KostFinder.Application.Common.Exceptions.FileSizeExceededException">Content exceeds the configured maximum size.</exception>
    Task<StoredFileDto> SaveFileAsync(FileUploadRequest request, CancellationToken cancellationToken = default);
}
