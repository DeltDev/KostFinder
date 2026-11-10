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
}