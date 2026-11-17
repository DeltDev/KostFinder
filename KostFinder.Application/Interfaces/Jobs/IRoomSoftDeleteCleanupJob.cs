namespace KostFinder.Application.Interfaces.Jobs;

/// <summary>
/// Contract for the scheduled background job that purges soft-deleted rooms.
/// </summary>
public interface IRoomSoftDeleteCleanupJob
{
    /// <summary>
    /// Purges expired soft-deleted rooms along with their image files.
    /// </summary>
    /// <param name="cancellationToken">Propagates notification that the execution has been cancelled.</param>
    /// <returns>The number of purged rooms.</returns>
    Task<int> ExecuteAsync(CancellationToken cancellationToken = default);
}
