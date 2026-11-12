using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Infrastructure.Repositories;

public class FacilityRepository(AppDbContext context) : IFacilityRepository
{
    public async Task<IReadOnlyList<Facility>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await context.Facilities
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Facility>> GetByIdsAsync(
        IEnumerable<int> ids,
        CancellationToken cancellationToken = default)
    {
        var idList = ids.Distinct().ToList();
        if (idList.Count == 0)
        {
            return [];
        }

        return await context.Facilities
            .AsNoTracking()
            .Where(f => idList.Contains(f.Id))
            .OrderBy(f => f.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Facility?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Facilities.FirstOrDefaultAsync(facility => facility.Id == id, cancellationToken);
    }

    public async Task<bool> FacilityNameExistsAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        var normalizedName = name.Trim().ToLowerInvariant();

        return await context.Facilities
            .AsNoTracking()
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
