namespace KostFinder.Application.DTOs.Dashboard;

/// <summary>
///     Every metric shown on the Administrator dashboard, grouped by the domain it belongs to.
/// </summary>
public record AdminDashboardResponseDto
{
    public AdminDashboardUsersDto Users { get; init; } = new();
    public AdminDashboardKostsDto Kosts { get; init; } = new();
    public AdminDashboardOfficesDto Offices { get; init; } = new();
    public AdminDashboardFacilitiesDto Facilities { get; init; } = new();
    public AdminDashboardReviewsDto Reviews { get; init; } = new();
    public IReadOnlyList<AdminDashboardRecentUserDto> RecentUsers { get; init; } = [];
}
