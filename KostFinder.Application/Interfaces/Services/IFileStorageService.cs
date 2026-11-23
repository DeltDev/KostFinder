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
    Task<ServiceResult<StoredFileDto>> SaveFileAsync(
        FileUploadRequest request,
        CancellationToken cancellationToken = default
    );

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
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Checks whether a stored image name still exists in local storage without reading its bytes,
    /// so callers can reject references to files that were never uploaded.
    /// </summary>
    /// <param name="category">Storage category the image lives in: `kosts`, `rooms` or `reviews`.</param>
    /// <param name="fileName">Public image name, e.g. `{guid}.webp` or `{guid}_thumb.webp`.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <returns><c>true</c> only when the category is supported, the name is a stored image name and the file exists.</returns>
    Task<bool> ImageExistsAsync(
        string category,
        string fileName,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Replaces an image that is already stored, keeping its file names: the upload is validated and
    /// converted exactly like <see cref="SaveFileAsync"/>, then the stored image and its thumbnail are
    /// overwritten with the new bytes.
    /// </summary>
    /// <param name="request">Content and metadata of the replacement image.</param>
    /// <param name="fileName">Stored image name to replace, e.g. `{guid}.webp`; its `_thumb.webp` is replaced too.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <returns>
    /// A successful result holding the replaced file under its existing name, or a failure result when the
    /// category or name is invalid, the image is not stored, or the upload is not a supported image.
    /// </returns>
    Task<ServiceResult<StoredFileDto>> ReplaceFileAsync(
        FileUploadRequest request,
        string fileName,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Moves any temporary image and thumbnail paths under <c>/images/temp/{category}/</c> into
    /// <c>/images/{category}/</c> and returns normalized permanent relative paths.
    /// </summary>
    Task<ServiceResult<IReadOnlyList<ImagePathPairDto>>> PromoteTempImagesAsync(
        string category,
        IReadOnlyList<ImagePathPairDto> images,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Moves permanently stored images back into temporary staging under their own file names, undoing
    /// <see cref="PromoteTempImagesAsync"/> when the change that needed them could not be saved.
    /// </summary>
    /// <param name="category">Storage category the images were promoted into, e.g. `reviews`.</param>
    /// <param name="permanentPaths">Permanent relative paths returned by <see cref="PromoteTempImagesAsync"/>.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <returns>A successful result holding the count of files moved back to temporary storage.</returns>
    Task<ServiceResult<int>> RestoreTempImagesAsync(
        string category,
        IEnumerable<string> permanentPaths,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Deletes temporary and spool files that were created or modified earlier than the specified threshold
    /// and that no stored row points at. Preserves .gitkeep files.
    /// </summary>
    /// <param name="referencedPaths">Image paths a stored row still points at, which are never deleted.</param>
    /// <param name="olderThan">Maximum age of temporary files to retain. If null, uses the configured retention.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <returns>A successful result holding the count of deleted files.</returns>
    Task<ServiceResult<int>> CleanupExpiredTempFilesAsync(
        IReadOnlyCollection<string> referencedPaths,
        TimeSpan? olderThan = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Deletes permanently stored image files that no stored row points at and that are older than the
    /// specified threshold, so photos dropped without a delete request do not pile up on disk.
    /// </summary>
    /// <param name="referencedPaths">Image paths a stored row still points at, which are never deleted.</param>
    /// <param name="olderThan">Maximum age of permanent files to retain. If null, uses the configured retention.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <returns>A successful result holding the count of deleted files.</returns>
    Task<ServiceResult<int>> CleanupOrphanedPermanentFilesAsync(
        IReadOnlyCollection<string> referencedPaths,
        TimeSpan? olderThan = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Safely deletes permanently stored image files from disk given their relative paths.
    /// Validates that files are within the storage root and does not delete dotfiles.
    /// </summary>
    /// <param name="relativePaths">Collection of relative image file paths (e.g., "/images/kosts/uuid.webp").</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <returns>A successful result holding the count of deleted files.</returns>
    Task<ServiceResult<int>> DeleteStoredFilesAsync(
        IEnumerable<string> relativePaths,
        CancellationToken cancellationToken = default
    );
}
