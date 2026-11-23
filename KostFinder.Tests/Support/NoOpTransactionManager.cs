using KostFinder.Application.Common.Transactions;

namespace KostFinder.Tests.Support;

/// <summary>
///     Stands in for a real transaction in mock-based unit tests, where no database is involved and the
///     commit/rollback behaviour is covered by the atomicity tests instead.
/// </summary>
public sealed class NoOpTransactionManager : ITransactionManager
{
    public Task<ITransaction> BeginAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<ITransaction>(new NoOpTransaction());

    private sealed class NoOpTransaction : ITransaction
    {
        public Task CommitAsync(CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
