using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Offices;

namespace KostFinder.Application.Interfaces.Services;

public interface IOfficeService
{
    Task<ServiceResult<IReadOnlyList<OfficeResponseDto>>> GetActiveOfficesAsync(
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<IReadOnlyList<OfficeResponseDto>>> GetAllOfficesAsync(
        OfficeFilterQueryDto? query = null,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<OfficeSummaryDto>> GetOfficeSummaryAsync(
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<OfficeResponseDto>> CreateOfficeAsync(
        CreateOfficeRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<OfficeResponseDto>> UpdateOfficeAsync(
        Guid id,
        UpdateOfficeRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<bool>> DeleteOfficeAsync(
        Guid id,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<OfficeResponseDto>> RestoreOfficeAsync(
        Guid id,
        CancellationToken cancellationToken = default
    );
}
