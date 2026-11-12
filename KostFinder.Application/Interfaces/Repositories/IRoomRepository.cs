using KostFinder.Domain.Models;

namespace KostFinder.Application.Interfaces.Repositories;

public interface IRoomRepository
{
    Task AddAsync(Room room, Guid updatedByUserId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(Guid kostId, string name, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(
        Guid kostId,
        string name,
        Guid excludeRoomId,
        CancellationToken cancellationToken = default);
    Task<Room?> GetByIdWithKostAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Room?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> UpdateAvailabilityAsync(
        Guid id,
        int availableRooms,
        DateTime updatedAt,
        CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Room room, Guid updatedByUserId, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(
        Guid id,
        Guid updatedByUserId,
        DateTime deletedAt,
        CancellationToken cancellationToken = default);
}
