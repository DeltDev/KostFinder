using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Offices;

namespace KostFinder.Application.Interfaces.Services;

public interface IOfficeService
{
    Task<ServiceResult<IReadOnlyList<OfficeResponseDto>>> GetAllOfficesAsync(
        CancellationToken cancellationToken = default);
}
