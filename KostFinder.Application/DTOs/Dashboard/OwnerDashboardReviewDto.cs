namespace KostFinder.Application.DTOs.Dashboard;

/// <summary>
///     A review on one of the authenticated Kost Owner's properties.
/// </summary>
public record OwnerDashboardReviewDto(
    Guid Id = default,
    string ReviewerName = "",
    string KostName = "",
    int Rating = 0,
    string Comment = "",
    DateTime CreatedAt = default
);
