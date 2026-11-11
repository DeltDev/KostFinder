using KostFinder.Domain.Models;

namespace KostFinder.Application.Interfaces.Repositories;

public interface IRoomRepository
{
    Task AddAsync(Room room, Guid updatedByUserId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(Guid kostId, string name, CancellationToken cancellationToken = default);
    Task<Room?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
}
