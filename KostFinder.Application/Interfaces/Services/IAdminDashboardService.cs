using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Dashboard;

namespace KostFinder.Application.Interfaces.Services;

public interface IAdminDashboardService
{
    Task<ServiceResult<AdminDashboardResponseDto>> GetAdminDashboardAsync(
        CancellationToken cancellationToken = default
    );
}
