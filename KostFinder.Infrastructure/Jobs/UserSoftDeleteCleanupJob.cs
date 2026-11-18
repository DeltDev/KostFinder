using KostFinder.Application.Configurations;
using KostFinder.Application.Interfaces.Jobs;
using KostFinder.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace KostFinder.Infrastructure.Jobs;

public class UserSoftDeleteCleanupJob(
    AppDbContext context,
    IOptions<SoftDeleteCleanupOptions> options,
    ILogger<UserSoftDeleteCleanupJob> logger
) : IUserSoftDeleteCleanupJob
{
    public async Task<int> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var config = options.Value.User;

        var cutoffUtc = DateTime.UtcNow.AddDays(-config.RetentionDays);

        var expiredUsers = await context.Users
            .IgnoreQueryFilters()
            .Where(u => u.IsDeleted && u.DeletedAt != null && u.DeletedAt <= cutoffUtc)
            .Take(config.BatchSize)
            .ToListAsync(cancellationToken);

        if (expiredUsers.Count == 0)
        {
            logger.LogDebug("No soft-deleted Users found older than cutoff {CutoffUtc}.", cutoffUtc);
            return 0;
        }

        context.Users.RemoveRange(expiredUsers);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Successfully purged {Count} soft-deleted Users older than {CutoffUtc}.",
            expiredUsers.Count,
            cutoffUtc
        );

        return expiredUsers.Count;
    }
}
