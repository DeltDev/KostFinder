using KostFinder.Application.Configurations;
using KostFinder.Application.Interfaces.Jobs;
using KostFinder.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace KostFinder.Infrastructure.Jobs;

/// <summary>
/// Background job that orchestrates the cleanup of expired temporary images and spool files.
/// </summary>
public sealed class CleanupTemporaryStorageJob(
    IFileStorageService fileStorageService,
    IOptions<FileStorageOptions> options,
    ILogger<CleanupTemporaryStorageJob> logger
) : ICleanupTemporaryStorageJob
{
    private readonly IFileStorageService _fileStorageService =
        fileStorageService ?? throw new ArgumentNullException(nameof(fileStorageService));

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

        var result = await _fileStorageService.CleanupExpiredTempFilesAsync(
            retention,
            cancellationToken
        );

        if (!result.IsSuccess)
        {
            throw new InvalidOperationException(
                $"Temporary storage cleanup failed: {result.Message}"
            );
        }

        _logger.LogInformation(
            "Completed temporary storage cleanup successfully. Deleted {Count} expired file(s).",
            result.Data
        );

        return result.Data;
    }
}
