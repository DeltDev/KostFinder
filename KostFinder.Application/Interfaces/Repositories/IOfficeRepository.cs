using KostFinder.Domain.Models;

namespace KostFinder.Application.Interfaces.Repositories;

public interface IOfficeRepository
{
    Task<IReadOnlyList<Office>> GetActiveAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Office>> GetAllAsync(CancellationToken cancellationToken = default);
}
