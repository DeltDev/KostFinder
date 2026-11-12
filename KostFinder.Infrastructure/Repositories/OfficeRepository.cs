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

    public async Task<IReadOnlyList<Office>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await context.Offices
            .AsNoTracking()
            .OrderBy(o => o.Name)
            .ToListAsync(cancellationToken);
    }
}
