namespace KostFinder.Application.DTOs.Dashboard;

/// <summary>
///     Kost, room and review totals scoped to the authenticated Kost Owner.
/// </summary>
public record OwnerDashboardSummaryDto(
    int TotalKosts = 0,
    int PublicCount = 0,
    int PrivateCount = 0,
    int TotalRooms = 0,
    int AvailableRooms = 0,
    int OccupiedRooms = 0,
    decimal AverageRating = 0,
    int ReviewCount = 0
);
