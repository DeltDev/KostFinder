namespace KostFinder.Application.DTOs.Dashboard;

/// <summary>
///     Every metric shown on the Human Resources dashboard in a single payload.
/// </summary>
public record HrDashboardResponseDto(
    HrDashboardSummaryDto Summary,
    IReadOnlyList<HrDashboardRecommendationDto> Recommendations,
    IReadOnlyList<HrDashboardLowRatingReviewDto> LowRatingReviews
);
