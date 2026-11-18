namespace KostFinder.Application.Interfaces.Jobs;

/// <summary>
/// Contract for the scheduled background job that purges soft-deleted offices.
/// </summary>
public interface IOfficeSoftDeleteCleanupJob
{
    /// <summary>
    /// Purges expired soft-deleted offices.
    /// </summary>
    /// <param name="cancellationToken">Propagates notification that the execution has been cancelled.</param>
    /// <returns>The number of purged offices.</returns>
    Task<int> ExecuteAsync(CancellationToken cancellationToken = default);
}
