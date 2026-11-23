using KostFinder.Application.DTOs.Offices;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Infrastructure.Repositories;

public class OfficeRepository(AppDbContext context) : IOfficeRepository
{
    public async Task<IReadOnlyList<Office>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        return await context.Offices
            .AsNoTracking()
            .Where(o => o.IsActive)
            .OrderBy(o => o.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Office>> GetAllAsync(
        OfficeFilterQueryDto? query = null,
        CancellationToken cancellationToken = default)
    {
        var queryable = context.Offices.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query?.Search))
        {
            var pattern = LikePattern.Contains(query.Search.Trim());
            queryable = queryable.Where(o =>
                EF.Functions.Like(o.Name, pattern, "\\") ||
                EF.Functions.Like(o.City, pattern, "\\") ||
                EF.Functions.Like(o.Address, pattern, "\\"));
        }

        if (query?.IsActive.HasValue != true)
            return await queryable
                .OrderBy(o => o.Name)
                .ToListAsync(cancellationToken);
        {
            var isActive = query.IsActive != null && query.IsActive.Value;
            queryable = queryable.Where(o => o.IsActive == isActive);
        }

        return await queryable
            .OrderBy(o => o.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<OfficeSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var totalOffices = await context.Offices
            .AsNoTracking()
            .CountAsync(cancellationToken);

        var activeOffices = await context.Offices
            .AsNoTracking()
            .CountAsync(o => o.IsActive, cancellationToken);

        var distinctCities = await context.Offices
            .AsNoTracking()
            .Select(o => o.City)
            .Distinct()
            .ToListAsync(cancellationToken);

        var totalCities = distinctCities
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();

        return new OfficeSummaryDto(totalOffices, activeOffices, totalCities);
    }

    public async Task<Office?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Offices
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public async Task<Office?> GetByIdIncludingDeletedAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        return await context.Offices
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var pattern = LikePattern.Escape(name.Trim());

        return await context.Offices
            .AsNoTracking()
            .AnyAsync(o => EF.Functions.Like(o.Name.Trim(), pattern, "\\"), cancellationToken);
    }

    public async Task AddAsync(Office office, CancellationToken cancellationToken = default)
    {
        await context.Offices.AddAsync(office, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(
        Office office,
        IReadOnlyCollection<KostOfficeDistance>? recalculatedDistances,
        CancellationToken cancellationToken = default)
    {
        var existing = await context.Offices
            .Include(o => o.KostOfficeDistances)
            .FirstOrDefaultAsync(o => o.Id == office.Id, cancellationToken);

        if (existing is null)
            return false;

        existing.Name = office.Name;
        existing.Address = office.Address;
        existing.City = office.City;
        existing.Latitude = office.Latitude;
        existing.Longitude = office.Longitude;
        existing.IsActive = office.IsActive;
        existing.UpdatedAt = office.UpdatedAt;

        if (recalculatedDistances is not null)
            await SyncDistancesAsync(existing, recalculatedDistances, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> SoftDeleteAsync(
        Guid id,
        DateTime deletedAt,
        CancellationToken cancellationToken = default
    )
    {
        var existing = await context.Offices
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (existing is null)
            return false;

        existing.DeletedAt = deletedAt;
        existing.UpdatedAt = deletedAt;

        await context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> RestoreAsync(
        Guid id,
        DateTime restoredAt,
        IReadOnlyCollection<KostOfficeDistance>? recalculatedDistances,
        CancellationToken cancellationToken = default
    )
    {
        var existing = await context.Offices
            .IgnoreQueryFilters()
            .Include(o => o.KostOfficeDistances)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (existing?.DeletedAt is null)
            return false;

        existing.DeletedAt = null;
        existing.UpdatedAt = restoredAt;

        if (recalculatedDistances is not null)
            await SyncDistancesAsync(existing, recalculatedDistances, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);

        return true;
    }

    private async Task SyncDistancesAsync(
        Office existing,
        IReadOnlyCollection<KostOfficeDistance> recalculatedDistances,
        CancellationToken cancellationToken)
    {
        var targetKostIds = recalculatedDistances.Select(d => d.KostId).ToHashSet();
        var distancesToRemove = existing.KostOfficeDistances
            .Where(d => !targetKostIds.Contains(d.KostId))
            .ToList();

        if (distancesToRemove.Count > 0)
            context.KostOfficeDistances.RemoveRange(distancesToRemove);

        var existingDistancesByKostId = existing.KostOfficeDistances.ToDictionary(d => d.KostId);
        var distancesToAdd = new List<KostOfficeDistance>();

        foreach (var distance in recalculatedDistances)
            if (existingDistancesByKostId.TryGetValue(distance.KostId, out var existingDistance))
            {
                existingDistance.DistanceMeters = distance.DistanceMeters;
                existingDistance.UpdatedAt = distance.UpdatedAt;
            }
            else
            {
                distancesToAdd.Add(distance);
            }

        if (distancesToAdd.Count > 0)
            await context.KostOfficeDistances.AddRangeAsync(distancesToAdd, cancellationToken);
    }
}