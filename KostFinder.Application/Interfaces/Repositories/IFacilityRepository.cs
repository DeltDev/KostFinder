using KostFinder.Domain.Models;

namespace KostFinder.Application.Interfaces.Repositories;

public interface IFacilityRepository
{
    Task<IReadOnlyList<Facility>> GetAllAsync(CancellationToken cancellationToken = default);
}