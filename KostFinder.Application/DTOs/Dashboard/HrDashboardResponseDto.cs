namespace KostFinder.Application.DTOs.Dashboard;

/// <summary>
///     Every metric shown on the Human Resources dashboard in a single payload.
/// </summary>
public record HrDashboardResponseDto
{
    public HrDashboardSummaryDto Summary { get; init; } = new();
    public IReadOnlyList<HrDashboardRecommendationDto> Recommendations { get; init; } = [];
    public IReadOnlyList<HrDashboardLowRatingReviewDto> LowRatingReviews { get; init; } = [];
}
