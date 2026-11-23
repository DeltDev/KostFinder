using KostFinder.Application.Configurations;
using KostFinder.Application.Interfaces.Jobs;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace KostFinder.Infrastructure.Jobs;

/// <summary>
/// Background job that orchestrates the cleanup of expired temporary images and spool files, plus the
/// permanent files no database row points at any more.
/// </summary>
public sealed class CleanupTemporaryStorageJob(
    IFileStorageService fileStorageService,
    IImageReferenceRepository imageReferenceRepository,
    IOptions<FileStorageOptions> options,
    ILogger<CleanupTemporaryStorageJob> logger
) : ICleanupTemporaryStorageJob
{
    private readonly IFileStorageService _fileStorageService =
        fileStorageService ?? throw new ArgumentNullException(nameof(fileStorageService));

    private readonly IImageReferenceRepository _imageReferenceRepository =
        imageReferenceRepository ?? throw new ArgumentNullException(nameof(imageReferenceRepository));

    private readonly FileStorageOptions _options =
        (options ?? throw new ArgumentNullException(nameof(options))).Value;

    private readonly ILogger<CleanupTemporaryStorageJob> _logger =
        logger ?? throw new ArgumentNullException(nameof(logger));

    /// <inheritdoc />
    public async Task<int> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting scheduled cleanup of temporary storage...");

        var retention = TimeSpan.FromHours(
            _options.TempFileRetentionHours > 0
                ? _options.TempFileRetentionHours
                : FileStorageOptions.Defaults.TempFileRetentionHours
        );

        // The sweeps only ever see paths, so they cannot know which files are still in use on their own.
        // A photo a stored row still points at is never deleted, however old it is.
        var referencedPaths = await _imageReferenceRepository.GetAllReferencedImagePathsAsync(
            cancellationToken
        );

        var temporaryResult = await _fileStorageService.CleanupExpiredTempFilesAsync(
            referencedPaths,
            retention,
            cancellationToken
        );

        if (!temporaryResult.IsSuccess)
        {
            throw new InvalidOperationException(
                $"Temporary storage cleanup failed: {temporaryResult.Message}"
            );
        }

        var permanentResult = await _fileStorageService.CleanupOrphanedPermanentFilesAsync(
            referencedPaths,
            retention,
            cancellationToken
        );

        if (!permanentResult.IsSuccess)
        {
            throw new InvalidOperationException(
                $"Permanent storage cleanup failed: {permanentResult.Message}"
            );
        }

        _logger.LogInformation(
            "Completed storage cleanup successfully. Deleted {TemporaryCount} expired temporary file(s) "
                + "and {PermanentCount} orphaned permanent file(s).",
            temporaryResult.Data,
            permanentResult.Data
        );

        return temporaryResult.Data + permanentResult.Data;
    }
}
