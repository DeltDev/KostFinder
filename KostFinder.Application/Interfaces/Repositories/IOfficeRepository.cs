using KostFinder.Application.DTOs.Offices;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Interfaces.Repositories;

public interface IOfficeRepository
{
    Task<IReadOnlyList<Office>> GetActiveAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Office>> GetAllAsync(
        OfficeFilterQueryDto? query = null,
        CancellationToken cancellationToken = default
    );

    Task<OfficeSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);
    Task<Office?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Office?> GetByIdIncludingDeletedAsync(
        Guid id,
        CancellationToken cancellationToken = default
    );

    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
    Task AddAsync(Office office, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
        Office office,
        IReadOnlyCollection<KostOfficeDistance>? recalculatedDistances,
        CancellationToken cancellationToken = default
    );

    Task<bool> SoftDeleteAsync(
        Guid id,
        DateTime deletedAt,
        CancellationToken cancellationToken = default
    );

    Task<bool> RestoreAsync(
        Guid id,
        DateTime restoredAt,
        IReadOnlyCollection<KostOfficeDistance>? recalculatedDistances,
        CancellationToken cancellationToken = default
    );
}