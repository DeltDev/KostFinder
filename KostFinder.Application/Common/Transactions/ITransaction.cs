namespace KostFinder.Application.Common.Transactions;

/// <summary>
///     A transaction owned by a service operation. Writes are committed only when
///     <see cref="CommitAsync" /> is called; disposing without committing rolls them back.
/// </summary>
public interface ITransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken cancellationToken = default);
}
