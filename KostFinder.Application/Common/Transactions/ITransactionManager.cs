namespace KostFinder.Application.Common.Transactions;

/// <summary>
///     Coordinates one database transaction across several writes, so a failure in a later step rolls back the
///     earlier ones instead of leaving a partially applied operation behind.
/// </summary>
public interface ITransactionManager
{
    Task<ITransaction> BeginAsync(CancellationToken cancellationToken = default);
}
