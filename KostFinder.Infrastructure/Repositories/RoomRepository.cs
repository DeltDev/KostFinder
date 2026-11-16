using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Domain.Enums;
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
        await SyncKostBasePriceAsync(
            room.KostId,
            excludeRoomId: null,
            candidatePrice: room.PriceMonthly,
            updatedByUserId,
            room.CreatedAt,
            revertPublishedToDraftIfNoRooms: false,
            cancellationToken);

        await context.Rooms.AddAsync(room, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> ExistsByNameAsync(
        Guid kostId,
        string name,
        CancellationToken cancellationToken = default) =>
        ExistsByNameInternalAsync(kostId, name, null, cancellationToken);

    public Task<bool> ExistsByNameAsync(
        Guid kostId,
        string name,
        Guid excludeRoomId,
        CancellationToken cancellationToken = default) =>
        ExistsByNameInternalAsync(kostId, name, excludeRoomId, cancellationToken);

    private async Task<bool> ExistsByNameInternalAsync(
        Guid kostId,
        string name,
        Guid? excludeRoomId,
        CancellationToken cancellationToken)
    {
        var normalizedName = name.Trim().ToLowerInvariant();

        return await context.Rooms
            .AsNoTracking()
            .AnyAsync(
                r => r.KostId == kostId
                     && (!excludeRoomId.HasValue || r.Id != excludeRoomId.Value)
                     && r.Name.ToLower() == normalizedName,
                cancellationToken);
    }

    public async Task<Room?> GetByIdWithKostAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await context.Rooms
            .AsNoTracking()
            .Include(r => r.Kost)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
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

    public async Task<bool> UpdateAvailabilityAsync(
        Guid id,
        int availableRooms,
        DateTime updatedAt,
        CancellationToken cancellationToken = default)
    {
        var existing = await context.Rooms
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (existing is null)
        {
            return false;
        }

        existing.AvailableRooms = availableRooms;
        existing.UpdatedAt = updatedAt;

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> UpdateAsync(
        Room room,
        Guid updatedByUserId,
        CancellationToken cancellationToken = default)
    {
        var existing = await context.Rooms
            .Include(r => r.Images)
            .Include(r => r.RoomFacilities)
            .FirstOrDefaultAsync(r => r.Id == room.Id, cancellationToken);

        if (existing is null)
        {
            return false;
        }

        existing.Name = room.Name;
        existing.AvailableRooms = room.AvailableRooms;
        existing.PriceMonthly = room.PriceMonthly;
        existing.Length = room.Length;
        existing.Width = room.Width;
        existing.Description = room.Description;
        existing.UpdatedAt = room.UpdatedAt;

        var existingImages = existing.Images.ToList();
        if (existingImages.Count > 0)
        {
            context.RoomImages.RemoveRange(existingImages);
        }

        if (room.Images.Count > 0)
        {
            await context.RoomImages.AddRangeAsync(room.Images, cancellationToken);
        }

        var targetFacilityIds = room.RoomFacilities.Select(rf => rf.FacilityId).ToHashSet();
        var facilitiesToRemove = existing.RoomFacilities
            .Where(rf => !targetFacilityIds.Contains(rf.FacilityId))
            .ToList();
        if (facilitiesToRemove.Count > 0)
        {
            context.RoomFacilities.RemoveRange(facilitiesToRemove);
        }

        var existingFacilityIds = existing.RoomFacilities.Select(rf => rf.FacilityId).ToHashSet();
        var facilitiesToAdd = targetFacilityIds
            .Where(facilityId => !existingFacilityIds.Contains(facilityId))
            .Select(facilityId => new RoomFacility
            {
                RoomId = existing.Id,
                FacilityId = facilityId
            })
            .ToList();
        if (facilitiesToAdd.Count > 0)
        {
            await context.RoomFacilities.AddRangeAsync(facilitiesToAdd, cancellationToken);
        }

        await SyncKostBasePriceAsync(
            existing.KostId,
            excludeRoomId: existing.Id,
            candidatePrice: existing.PriceMonthly,
            updatedByUserId,
            existing.UpdatedAt ?? DateTime.UtcNow,
            revertPublishedToDraftIfNoRooms: false,
            cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        Guid updatedByUserId,
        DateTime deletedAt,
        CancellationToken cancellationToken = default)
    {
        var existing = await context.Rooms
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (existing is null)
        {
            return false;
        }

        var kostId = existing.KostId;
        existing.DeletedAt = deletedAt;
        existing.UpdatedAt = deletedAt;

        await SyncKostBasePriceAsync(
            kostId,
            excludeRoomId: id,
            candidatePrice: null,
            updatedByUserId,
            deletedAt,
            revertPublishedToDraftIfNoRooms: true,
            cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task SyncKostBasePriceAsync(
        Guid kostId,
        Guid? excludeRoomId,
        decimal? candidatePrice,
        Guid updatedByUserId,
        DateTime timestamp,
        bool revertPublishedToDraftIfNoRooms,
        CancellationToken cancellationToken)
    {
        var pricesQuery = context.Rooms
            .AsNoTracking()
            .Where(r => r.KostId == kostId);

        if (excludeRoomId.HasValue)
        {
            pricesQuery = pricesQuery.Where(r => r.Id != excludeRoomId.Value);
        }

        // Load prices in memory because SQLite stores decimal as TEXT and compares lexicographically in SQL MIN().
        var remainingPrices = await pricesQuery
            .Select(r => r.PriceMonthly)
            .ToListAsync(cancellationToken);

        if (candidatePrice.HasValue)
        {
            remainingPrices.Add(candidatePrice.Value);
        }

        var hasRooms = remainingPrices.Count > 0;
        var targetBasePrice = hasRooms ? remainingPrices.Min() : 0m;

        var kost = await context.KostProperties
            .FirstOrDefaultAsync(k => k.Id == kostId, cancellationToken);

        if (kost is null)
        {
            return;
        }

        var shouldRevertToPrivate = revertPublishedToDraftIfNoRooms
            && !hasRooms
            && kost.Status == PublicationStatus.Public;

        if (kost.BasePriceMonthly != targetBasePrice || shouldRevertToPrivate)
        {
            kost.BasePriceMonthly = targetBasePrice;
            if (shouldRevertToPrivate)
            {
                kost.Status = PublicationStatus.Private;
            }

            kost.UpdatedAt = timestamp;
            kost.UpdatedByUserId = updatedByUserId;
        }
    }
}
