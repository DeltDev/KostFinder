using KostFinder.Application.Configurations;
using KostFinder.Application.Interfaces.Jobs;
using KostFinder.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace KostFinder.Infrastructure.Jobs;

public class OfficeSoftDeleteCleanupJob(
    AppDbContext context,
    IOptions<SoftDeleteCleanupOptions> options,
    ILogger<OfficeSoftDeleteCleanupJob> logger
) : IOfficeSoftDeleteCleanupJob
{
    public async Task<int> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var config = options.Value.Office;

        var cutoffUtc = DateTime.UtcNow.AddDays(-config.RetentionDays);

        var expiredOffices = await context.Offices
            .IgnoreQueryFilters()
            .Where(o => o.DeletedAt != null && o.DeletedAt <= cutoffUtc)
            .Take(config.BatchSize)
            .ToListAsync(cancellationToken);

        if (expiredOffices.Count == 0)
        {
            logger.LogDebug("No soft-deleted Offices found older than cutoff {CutoffUtc}.", cutoffUtc);
            return 0;
        }

        context.Offices.RemoveRange(expiredOffices);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Successfully purged {Count} soft-deleted Offices older than {CutoffUtc}.",
            expiredOffices.Count, cutoffUtc);

        return expiredOffices.Count;
    }
}
