using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Infrastructure.Repositories;

public class RoomRepository(AppDbContext context) : IRoomRepository
{
    public async Task AddAsync(
        Room room,
        Guid updatedByUserId,
        CancellationToken cancellationToken = default)
    {
        var existingPrices = await context.Rooms
            .AsNoTracking()
            .Where(r => r.KostId == room.KostId)
            .Select(r => r.PriceMonthly)
            .ToListAsync(cancellationToken);

        var targetBasePrice = existingPrices.Count > 0
            ? Math.Min(existingPrices.Min(), room.PriceMonthly)
            : room.PriceMonthly;

        var kost = await context.KostProperties
            .FirstOrDefaultAsync(k => k.Id == room.KostId, cancellationToken);

        await context.Rooms.AddAsync(room, cancellationToken);

        if (kost is not null && kost.BasePriceMonthly != targetBasePrice)
        {
            kost.BasePriceMonthly = targetBasePrice;
            kost.UpdatedAt = room.CreatedAt;
            kost.UpdatedByUserId = updatedByUserId;
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(
        Guid kostId,
        string name,
        CancellationToken cancellationToken = default)
    {
        var normalizedName = name.Trim().ToLowerInvariant();

        return await context.Rooms
            .AsNoTracking()
            .AnyAsync(r => r.KostId == kostId && r.Name.ToLower() == normalizedName, cancellationToken);
    }

    public async Task<Room?> GetByIdWithDetailsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await context.Rooms
            .AsNoTracking()
            .Include(r => r.Kost)
            .Include(r => r.Images.OrderBy(i => i.DisplayOrder))
            .Include(r => r.RoomFacilities)
                .ThenInclude(rf => rf.Facility)
            .AsSplitQuery()
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }
}
