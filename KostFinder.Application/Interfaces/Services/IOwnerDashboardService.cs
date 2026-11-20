using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Dashboard;

namespace KostFinder.Application.Interfaces.Services;

public interface IOwnerDashboardService
{
    Task<ServiceResult<OwnerDashboardResponseDto>> GetOwnerDashboardAsync(
        CancellationToken cancellationToken = default
    );
}
