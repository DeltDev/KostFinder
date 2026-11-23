using KostFinder.Application.Common.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace KostFinder.Infrastructure.Persistence;

/// <summary>
///     Starts an EF Core transaction on the scoped <see cref="AppDbContext" />. Every <c>SaveChanges</c>
///     performed by Identity or a repository while the transaction is active participates in it, and only
///     <see cref="ITransaction.CommitAsync" /> makes those writes permanent.
/// </summary>
public sealed class TransactionManager(AppDbContext context) : ITransactionManager
{
    public async Task<ITransaction> BeginAsync(CancellationToken cancellationToken = default)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        return new Transaction(transaction);
    }

    private sealed class Transaction(IDbContextTransaction transaction) : ITransaction
    {
        public Task CommitAsync(CancellationToken cancellationToken = default) =>
            transaction.CommitAsync(cancellationToken);

        public ValueTask DisposeAsync() => transaction.DisposeAsync();
    }
}
