using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Infrastructure.Repositories;

public class KostRepository(AppDbContext context) : IKostRepository
{
    public async Task AddAsync(KostProperty kost, CancellationToken cancellationToken = default)
    {
        await context.KostProperties.AddAsync(kost, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<KostProperty?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.KostProperties
            .AsNoTracking()
            .FirstOrDefaultAsync(k => k.Id == id, cancellationToken);
    }

    public async Task<KostProperty?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.KostProperties
            .AsNoTracking()
            .Include(k => k.Images.OrderBy(i => i.DisplayOrder))
            .Include(k => k.KostFacilities)
                .ThenInclude(kf => kf.Facility)
            .Include(k => k.KostOfficeDistances.Where(kod => kod.Office != null && kod.Office.IsActive))
                .ThenInclude(kod => kod.Office)
            .Include(k => k.Rooms)
                .ThenInclude(r => r.Images.OrderBy(i => i.DisplayOrder))
            .Include(k => k.Rooms)
                .ThenInclude(r => r.RoomFacilities)
                    .ThenInclude(rf => rf.Facility)
            .AsSplitQuery()
            .FirstOrDefaultAsync(k => k.Id == id, cancellationToken);
    }
}
