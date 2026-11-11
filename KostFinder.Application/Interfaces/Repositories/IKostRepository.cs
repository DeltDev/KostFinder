using KostFinder.Domain.Models;

namespace KostFinder.Application.Interfaces.Repositories;

public interface IKostRepository
{
    Task AddAsync(KostProperty kost, CancellationToken cancellationToken = default);
    Task<KostProperty?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<KostProperty?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
}
