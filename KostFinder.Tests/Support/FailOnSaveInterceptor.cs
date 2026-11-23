using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace KostFinder.Tests.Support;

/// <summary>
///     Simulates a database failure on a specific <c>SaveChanges</c> call. A save is matched by the entity
///     types it is about to persist, so a test can fail exactly the second step of a multi-step operation
///     without depending on the order in which unrelated entities happen to be saved.
/// </summary>
public sealed class FailOnSaveInterceptor(Type entityType, int occurrence = 1) : SaveChangesInterceptor
{
    private int _matches;

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ThrowIfTargetSave(eventData);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        ThrowIfTargetSave(eventData);
        return base.SavingChanges(eventData, result);
    }

    private void ThrowIfTargetSave(DbContextEventData eventData)
    {
        var context = eventData.Context;
        if (context is null)
        {
            return;
        }

        var targetsSave = context.ChangeTracker
            .Entries()
            .Any(entry => entityType.IsInstanceOfType(entry.Entity));

        if (!targetsSave)
        {
            return;
        }

        _matches++;
        if (_matches == occurrence)
        {
            throw new SimulatedDatabaseFailureException(
                $"Simulated database failure on save that contains {entityType.Name}.");
        }
    }
}
