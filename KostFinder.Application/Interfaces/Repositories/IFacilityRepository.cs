using KostFinder.Application.Common.Models;
using KostFinder.Application.DTOs.Facilities;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Interfaces.Repositories;

public interface IFacilityRepository
{
    Task<PagedResult<Facility>> GetPagedAsync(
        FacilityQueryDto query,
        CancellationToken cancellationToken = default
    );

    Task<IReadOnlyList<Facility>> GetAllAsync(
        IReadOnlyList<FacilityCategory>? categories = null,
        CancellationToken cancellationToken = default
    );

    Task<IReadOnlyList<Facility>> GetByIdsAsync(
        IEnumerable<int> ids,
        CancellationToken cancellationToken = default
    );
    Task<Facility?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
    Task<bool> FacilityNameExistsAsync(string name, CancellationToken cancellationToken = default);
    Task AddAsync(Facility facility, CancellationToken cancellationToken = default);
    Task UpdateAsync(Facility facility, CancellationToken cancellationToken = default);
    Task DeleteAsync(Facility facility, CancellationToken cancellationToken = default);
}
