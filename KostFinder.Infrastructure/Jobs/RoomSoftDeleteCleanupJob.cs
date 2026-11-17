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

        if (config.DeletePhysicalFiles)
        {
            var filePaths = new List<string>();

            foreach (var room in expiredRooms)
            {
                foreach (var img in room.Images)
                {
                    if (!string.IsNullOrWhiteSpace(img.ImagePath)) filePaths.Add(img.ImagePath);
                    if (!string.IsNullOrWhiteSpace(img.ThumbnailPath)) filePaths.Add(img.ThumbnailPath);
                }
            }

            if (filePaths.Count > 0)
            {
                var fileDeleteResult = await fileStorageService.DeleteStoredFilesAsync(filePaths, cancellationToken);
                logger.LogInformation("Deleted {Count} physical image files for purged Rooms.", fileDeleteResult.Data);
            }
        }

        context.Rooms.RemoveRange(expiredRooms);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Successfully purged {Count} soft-deleted Rooms older than {CutoffUtc}.",
            expiredRooms.Count, cutoffUtc);

        return expiredRooms.Count;
    }
}
