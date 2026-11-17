namespace KostFinder.Application.Interfaces.Jobs;

/// <summary>
/// Contract for the scheduled background job that cleans up expired temporary storage files.
/// </summary>
public interface ICleanupTemporaryStorageJob
{
    /// <summary>
    /// Executes the cleanup process for temporary storage files.
    /// </summary>
    /// <param name="cancellationToken">Propagates notification that the execution has been cancelled.</param>
    /// <returns>The number of deleted files.</returns>
    Task<int> ExecuteAsync(CancellationToken cancellationToken = default);
}
