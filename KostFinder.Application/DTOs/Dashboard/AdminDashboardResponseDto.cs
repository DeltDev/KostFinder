namespace KostFinder.Application.DTOs.Dashboard;

/// <summary>
///     Every metric shown on the Administrator dashboard, grouped by the domain it belongs to.
/// </summary>
public record AdminDashboardResponseDto(
    AdminDashboardUsersDto Users,
    AdminDashboardKostsDto Kosts,
    AdminDashboardOfficesDto Offices,
    AdminDashboardFacilitiesDto Facilities,
    AdminDashboardReviewsDto Reviews,
    IReadOnlyList<AdminDashboardRecentUserDto> RecentUsers
);
