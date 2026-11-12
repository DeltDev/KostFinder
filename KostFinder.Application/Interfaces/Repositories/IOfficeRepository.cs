using KostFinder.Application.DTOs.Offices;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Interfaces.Repositories;

public interface IOfficeRepository
{
    Task<IReadOnlyList<Office>> GetActiveAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Office>> GetAllAsync(
        OfficeFilterQueryDto? query = null,
        CancellationToken cancellationToken = default);

    Task<OfficeSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);
}
