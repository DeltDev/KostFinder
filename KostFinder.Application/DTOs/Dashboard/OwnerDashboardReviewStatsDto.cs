namespace KostFinder.Application.DTOs.Dashboard;

/// <summary>
///     Aggregate review rating and count across every kost owned by a Kost Owner.
/// </summary>
public record OwnerDashboardReviewStatsDto(int ReviewCount = 0, decimal AverageRating = 0);
