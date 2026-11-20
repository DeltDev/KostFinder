using System.Diagnostics.CodeAnalysis;

namespace KostFinder.Application.DTOs.Dashboard;

/// <summary>
///     Kost totals on the Administrator dashboard.
/// </summary>
[SuppressMessage("ReSharper", "NotAccessedPositionalProperty.Global")]
public record AdminDashboardKostsDto(
    int TotalKosts = 0,
    int PublicCount = 0,
    int PrivateCount = 0,
    int UnassignedCount = 0
);
