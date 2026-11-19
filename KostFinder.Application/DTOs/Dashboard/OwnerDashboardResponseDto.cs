namespace KostFinder.Application.DTOs.Dashboard;

/// <summary>
///     Every metric shown on the Kost Owner dashboard in a single payload.
/// </summary>
public record OwnerDashboardResponseDto(
    OwnerDashboardSummaryDto Summary,
    IReadOnlyList<OwnerDashboardKostDto> Kosts,
    IReadOnlyList<OwnerDashboardReviewDto> RecentReviews
);
