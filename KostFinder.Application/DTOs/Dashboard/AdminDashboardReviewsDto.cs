namespace KostFinder.Application.DTOs.Dashboard;

/// <summary>
///     Review metrics on the Administrator dashboard.
/// </summary>
public record AdminDashboardReviewsDto(int LowRatingLast30Days = 0);
