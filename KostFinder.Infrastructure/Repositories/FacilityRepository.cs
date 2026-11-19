using KostFinder.Application.Common.Models;
using KostFinder.Application.DTOs.Facilities;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Infrastructure.Repositories;

public class FacilityRepository(AppDbContext context) : IFacilityRepository
{
    public async Task<PagedResult<Facility>> GetPagedAsync(
        FacilityQueryDto query,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(query);

        var facilities = context.Facilities.AsNoTracking();

        var searchTerm = query.SearchTerm?.Trim();
        if (!string.IsNullOrEmpty(searchTerm))
        {
            var pattern = $"%{searchTerm.ToLower()}%";
            facilities = facilities.Where(facility =>
                EF.Functions.Like(facility.Name.ToLower(), pattern)
            );
        }

        if (query.Category is not null)
        {
            facilities = facilities.Where(facility => facility.Category == query.Category);
        }

        var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
        var totalCount = await facilities.CountAsync(cancellationToken);

        var items = await facilities
            .OrderBy(facility => facility.Name)
            .ThenBy(facility => facility.Id)
            .Skip((pageNumber - 1) * FacilityQueryDto.PageSize)
            .Take(FacilityQueryDto.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Facility>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = FacilityQueryDto.PageSize,
            TotalCount = totalCount,
        };
    }

    public async Task<IReadOnlyList<Facility>> GetAllAsync(
        IReadOnlyList<FacilityCategory>? categories = null,
        CancellationToken cancellationToken = default
    )
    {
        var query = context.Facilities.AsNoTracking();

        if (categories is not null && categories.Count > 0)
        {
            query = query.Where(facility => categories.Contains(facility.Category));
        }

        return await query
            .OrderBy(facility => facility.Name)
            .ThenBy(facility => facility.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Facility>> GetByIdsAsync(
        IEnumerable<int> ids,
        CancellationToken cancellationToken = default
    )
    {
        var idList = ids.Distinct().ToList();
        if (idList.Count == 0)
        {
            return [];
        }

        return await context
            .Facilities.AsNoTracking()
            .Where(f => idList.Contains(f.Id))
            .OrderBy(f => f.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Facility?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Facilities.FirstOrDefaultAsync(
            facility => facility.Id == id,
            cancellationToken
        );
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return context.Facilities.AsNoTracking().CountAsync(cancellationToken);
    }

    public async Task<bool> FacilityNameExistsAsync(
        string name,
        CancellationToken cancellationToken = default
    )
    {
        var normalizedName = name.Trim().ToLowerInvariant();

        return await context
            .Facilities.AsNoTracking()
            .AnyAsync(facility => facility.Name.ToLower() == normalizedName, cancellationToken);
    }

    public async Task AddAsync(Facility facility, CancellationToken cancellationToken = default)
    {
        await context.Facilities.AddAsync(facility, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Facility facility, CancellationToken cancellationToken = default)
    {
        context.Facilities.Update(facility);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Facility facility, CancellationToken cancellationToken = default)
    {
        context.Facilities.Remove(facility);
        await context.SaveChangesAsync(cancellationToken);
    }
}
