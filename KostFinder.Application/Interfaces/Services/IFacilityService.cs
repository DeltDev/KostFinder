using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Facilities;
using KostFinder.Domain.Enums;

namespace KostFinder.Application.Interfaces.Services;

public interface IFacilityService
{
    Task<ServiceResult<PagedResult<FacilityDto>>> GetFacilitiesAsync(
        FacilityQueryDto query,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<IReadOnlyList<FacilityDto>>> GetAllFacilitiesAsync(
        IReadOnlyList<FacilityCategory>? categories = null,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<CreateFacilityDtoResponse>> CreateFacilityAsync(
        CreateFacilityDto dto,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<UpdateFacilityDtoResponse>> UpdateFacilityAsync(
        int id,
        UpdateFacilityDto dto,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<bool>> DeleteFacilityAsync(
        int id,
        CancellationToken cancellationToken = default
    );
}
