namespace KostFinder.Application.Interfaces.Jobs;

/// <summary>
/// Contract for the scheduled background job that purges soft-deleted kost properties.
/// </summary>
public interface IKostSoftDeleteCleanupJob
{
    /// <summary>
    /// Purges expired soft-deleted kost properties along with their image files.
    /// </summary>
    /// <param name="cancellationToken">Propagates notification that the execution has been cancelled.</param>
    /// <returns>The number of purged kost properties.</returns>
    Task<int> ExecuteAsync(CancellationToken cancellationToken = default);
}
