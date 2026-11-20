namespace KostFinder.Application.DTOs.Dashboard;

/// <summary>
///     User totals on the Administrator dashboard, including the accounts created in the current UTC month.
/// </summary>
public record AdminDashboardUsersDto(
    int TotalUsers = 0,
    int NewUsersThisMonth = 0,
    int UserCount = 0,
    int KostOwnerCount = 0,
    int HumanResourcesCount = 0,
    int AdminCount = 0
);
