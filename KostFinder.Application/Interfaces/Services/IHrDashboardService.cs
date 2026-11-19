using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Dashboard;

namespace KostFinder.Application.Interfaces.Services;

public interface IHrDashboardService
{
    Task<ServiceResult<HrDashboardResponseDto>> GetHrDashboardAsync(
        CancellationToken cancellationToken = default
    );
}
