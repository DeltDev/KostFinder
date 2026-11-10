using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Facilities;

namespace KostFinder.Application.Interfaces.Services;

public interface IFacilityServices
{
    Task<ServiceResult<IReadOnlyList<FacilityCategoryGroupDto>>> GetFacilitiesAsync(CancellationToken cancellationToken = default);
}