using System.Diagnostics.CodeAnalysis;

namespace KostFinder.Application.DTOs.Dashboard;

/// <summary>
///     A kost recommended by Human Resources, shown with the details needed for onboarding.
/// </summary>
[SuppressMessage("ReSharper", "NotAccessedPositionalProperty.Global")]
public record HrDashboardRecommendationDto(
    Guid Id = default,
    string Name = "",
    string Area = "",
    decimal DistanceKm = 0,
    int AvailableRooms = 0,
    decimal MonthlyPrice = 0,
    decimal Rating = 0
);
