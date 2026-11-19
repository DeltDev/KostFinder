namespace KostFinder.Application.DTOs.Dashboard;

/// <summary>
///     Kost and review totals on the Human Resources dashboard.
/// </summary>
public record HrDashboardSummaryDto(
    int TotalKosts = 0,
    int PublicCount = 0,
    int PrivateCount = 0,
    int UnassignedCount = 0,
    int TotalRooms = 0,
    int AvailableRooms = 0,
    int LowRatingLast30Days = 0,
    int RecommendedCount = 0
);
