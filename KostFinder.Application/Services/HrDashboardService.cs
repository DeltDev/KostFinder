using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Dashboard;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;

namespace KostFinder.Application.Services;

/// <summary>
///     Composes the Human Resources dashboard metrics from the kost and review repositories.
/// </summary>
public class HrDashboardService(
    IKostRepository kostRepository,
    IReviewRepository reviewRepository
) : IHrDashboardService
{
    private const int RecommendationLimit = 3;
    private const int LowRatingReviewLimit = 3;
    private const int LowRatingThreshold = 2;
    private const int LowRatingWindowDays = 30;

    public async Task<ServiceResult<HrDashboardResponseDto>> GetHrDashboardAsync(
        CancellationToken cancellationToken = default
    )
    {
        var lowRatingSince = DateTime.UtcNow.AddDays(-LowRatingWindowDays);

        var kostSummary = await kostRepository.GetManageSummaryAsync(
            cancellationToken: cancellationToken
        );
        var lowRatingReviewCount = await reviewRepository.CountLowRatedSinceAsync(
            LowRatingThreshold,
            lowRatingSince,
            cancellationToken
        );
        var recommendedCount = await kostRepository.CountRecommendedAsync(cancellationToken);
        var recommendations = await kostRepository.GetHrRecommendedAsync(
            RecommendationLimit,
            cancellationToken
        );
        var lowRatingReviews = await reviewRepository.GetRecentLowRatedAsync(
            LowRatingThreshold,
            lowRatingSince,
            LowRatingReviewLimit,
            cancellationToken
        );

        var response = new HrDashboardResponseDto
        {
            Summary = new HrDashboardSummaryDto(
                TotalKosts: kostSummary.TotalKosts,
                PublicCount: kostSummary.PublicCount,
                PrivateCount: kostSummary.PrivateCount,
                UnassignedCount: kostSummary.UnassignedCount,
                TotalRooms: kostSummary.TotalRooms,
                AvailableRooms: kostSummary.AvailableRooms,
                LowRatingLast30Days: lowRatingReviewCount,
                RecommendedCount: recommendedCount
            ),
            Recommendations = recommendations,
            LowRatingReviews = lowRatingReviews
                .Select(review => new HrDashboardLowRatingReviewDto(
                    Id: review.Id,
                    ReviewerName: review.UserName,
                    KostName: review.KostName,
                    Rating: review.Rating,
                    Comment: review.Comment,
                    CreatedAt: review.CreatedAt
                ))
                .ToList(),
        };

        return ServiceResult<HrDashboardResponseDto>.Success(
            response,
            "HR dashboard retrieved successfully."
        );
    }
}
