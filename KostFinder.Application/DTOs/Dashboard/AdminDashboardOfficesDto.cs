namespace KostFinder.Application.DTOs.Dashboard;

/// <summary>
///     Office totals on the Administrator dashboard.
/// </summary>
public record AdminDashboardOfficesDto(
    int TotalOffices = 0,
    int ActiveOffices = 0,
    int InactiveOffices = 0,
    int TotalCities = 0
);
