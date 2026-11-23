using KostFinder.Application.Configurations;
using KostFinder.Application.Interfaces.Jobs;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace KostFinder.Infrastructure.Jobs;

public class KostSoftDeleteCleanupJob(
    AppDbContext context,
    IFileStorageService fileStorageService,
    IOptions<SoftDeleteCleanupOptions> options,
    ILogger<KostSoftDeleteCleanupJob> logger
) : IKostSoftDeleteCleanupJob
{
    public async Task<int> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var config = options.Value.Kost;

        var cutoffUtc = DateTime.UtcNow.AddDays(-config.RetentionDays);

        var expiredKosts = await context.KostProperties
            .IgnoreQueryFilters()
            .Include(k => k.Images)
            .Include(k => k.Rooms)
            .ThenInclude(r => r.Images)
            .Include(k => k.Reviews)
            .ThenInclude(rv => rv.Images)
            .Where(k => k.DeletedAt != null && k.DeletedAt <= cutoffUtc)
            .Take(config.BatchSize)
            .ToListAsync(cancellationToken);

        if (expiredKosts.Count == 0)
        {
            logger.LogDebug("No soft-deleted KostProperties found older than cutoff {CutoffUtc}.", cutoffUtc);
            return 0;
        }

        var filePaths = new List<string>();
        if (config.DeletePhysicalFiles)
        {
            foreach (var kost in expiredKosts)
            {
                foreach (var img in kost.Images)
                {
                    if (!string.IsNullOrWhiteSpace(img.ImagePath)) filePaths.Add(img.ImagePath);
                    if (!string.IsNullOrWhiteSpace(img.ThumbnailPath)) filePaths.Add(img.ThumbnailPath);
                }

                foreach (var room in kost.Rooms)
                {
                    foreach (var rImg in room.Images)
                    {
                        if (!string.IsNullOrWhiteSpace(rImg.ImagePath)) filePaths.Add(rImg.ImagePath);
                        if (!string.IsNullOrWhiteSpace(rImg.ThumbnailPath)) filePaths.Add(rImg.ThumbnailPath);
                    }
                }

                foreach (var review in kost.Reviews)
                {
                    foreach (var rvImg in review.Images)
                    {
                        if (!string.IsNullOrWhiteSpace(rvImg.ImagePath)) filePaths.Add(rvImg.ImagePath);
                        if (!string.IsNullOrWhiteSpace(rvImg.ThumbnailPath)) filePaths.Add(rvImg.ThumbnailPath);
                    }
                }
            }
        }

        // The rows are still in the database until this save commits, so deleting the files first would leave
        // every row pointing at a file that no longer exists if the purge fails. Orphan files are recoverable;
        // dangling rows are not.
        context.KostProperties.RemoveRange(expiredKosts);
        await context.SaveChangesAsync(cancellationToken);

        if (filePaths.Count > 0)
        {
            var fileDeleteResult = await fileStorageService.DeleteStoredFilesAsync(filePaths, cancellationToken);
            logger.LogInformation("Deleted {Count} physical image files for purged KostProperties.",
                fileDeleteResult.Data);
        }

        logger.LogInformation("Successfully purged {Count} soft-deleted KostProperties older than {CutoffUtc}.",
            expiredKosts.Count, cutoffUtc);

        return expiredKosts.Count;
    }
}
