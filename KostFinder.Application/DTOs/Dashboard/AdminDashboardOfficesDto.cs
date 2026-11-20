using System.Diagnostics.CodeAnalysis;

namespace KostFinder.Application.DTOs.Dashboard;

/// <summary>
///     Office totals on the Administrator dashboard.
/// </summary>
[SuppressMessage("ReSharper", "NotAccessedPositionalProperty.Global")]
public record AdminDashboardOfficesDto(
    int TotalOffices = 0,
    int ActiveOffices = 0,
    int InactiveOffices = 0,
    int TotalCities = 0
);
