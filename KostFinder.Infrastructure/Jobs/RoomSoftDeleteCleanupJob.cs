using KostFinder.Application.Configurations;
using KostFinder.Application.Interfaces.Jobs;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace KostFinder.Infrastructure.Jobs;

public class RoomSoftDeleteCleanupJob(
    AppDbContext context,
    IFileStorageService fileStorageService,
    IOptions<SoftDeleteCleanupOptions> options,
    ILogger<RoomSoftDeleteCleanupJob> logger
) : IRoomSoftDeleteCleanupJob
{
    public async Task<int> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var config = options.Value.Room;

        var cutoffUtc = DateTime.UtcNow.AddDays(-config.RetentionDays);

        var expiredRooms = await context.Rooms
            .IgnoreQueryFilters()
            .Include(r => r.Images)
            .Where(r => r.DeletedAt != null && r.DeletedAt <= cutoffUtc)
            .Take(config.BatchSize)
            .ToListAsync(cancellationToken);

        if (expiredRooms.Count == 0)
        {
            logger.LogDebug("No soft-deleted Rooms found older than cutoff {CutoffUtc}.", cutoffUtc);
            return 0;
        }

        var filePaths = new List<string>();
        if (config.DeletePhysicalFiles)
        {
            foreach (var room in expiredRooms)
            {
                foreach (var img in room.Images)
                {
                    if (!string.IsNullOrWhiteSpace(img.ImagePath)) filePaths.Add(img.ImagePath);
                    if (!string.IsNullOrWhiteSpace(img.ThumbnailPath)) filePaths.Add(img.ThumbnailPath);
                }
            }
        }

        // The rows are still in the database until this save commits, so deleting the files first would leave
        // every row pointing at a file that no longer exists if the purge fails. Orphan files are recoverable;
        // dangling rows are not.
        context.Rooms.RemoveRange(expiredRooms);
        await context.SaveChangesAsync(cancellationToken);

        if (filePaths.Count > 0)
        {
            var fileDeleteResult = await fileStorageService.DeleteStoredFilesAsync(filePaths, cancellationToken);
            logger.LogInformation("Deleted {Count} physical image files for purged Rooms.", fileDeleteResult.Data);
        }

        logger.LogInformation("Successfully purged {Count} soft-deleted Rooms older than {CutoffUtc}.",
            expiredRooms.Count, cutoffUtc);

        return expiredRooms.Count;
    }
}
