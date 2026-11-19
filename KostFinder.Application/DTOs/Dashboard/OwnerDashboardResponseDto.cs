namespace KostFinder.Application.DTOs.Dashboard;

/// <summary>
///     Every metric shown on the Kost Owner dashboard in a single payload.
/// </summary>
public record OwnerDashboardResponseDto
{
    public OwnerDashboardSummaryDto Summary { get; init; } = new();
    public IReadOnlyList<OwnerDashboardKostDto> Kosts { get; init; } = [];
    public IReadOnlyList<OwnerDashboardReviewDto> RecentReviews { get; init; } = [];
}
