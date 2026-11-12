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
            var term = query.Search.Trim().ToLower();
            queryable = queryable.Where(o =>
                o.Name.ToLower().Contains(term) ||
                o.City.ToLower().Contains(term) ||
                o.Address.ToLower().Contains(term));
        }

        if (query?.IsActive.HasValue == true)
        {
            var isActive = query.IsActive.Value;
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

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var normalizedName = name.Trim().ToLowerInvariant();

        return await context.Offices
            .AsNoTracking()
            .AnyAsync(o => o.Name.Trim().ToLower() == normalizedName, cancellationToken);
    }

    public async Task AddAsync(Office office, CancellationToken cancellationToken = default)
    {
        await context.Offices.AddAsync(office, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}
