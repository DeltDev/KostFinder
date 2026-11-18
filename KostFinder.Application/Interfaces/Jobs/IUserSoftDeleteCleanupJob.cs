namespace KostFinder.Application.Interfaces.Jobs;

/// <summary>
/// Contract for the scheduled background job that purges soft-deleted users.
/// </summary>
public interface IUserSoftDeleteCleanupJob
{
    /// <summary>
    /// Purges expired soft-deleted users.
    /// </summary>
    /// <param name="cancellationToken">Propagates notification that the execution has been cancelled.</param>
    /// <returns>The number of purged users.</returns>
    Task<int> ExecuteAsync(CancellationToken cancellationToken = default);
}
