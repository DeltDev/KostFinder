using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Dashboard;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;

namespace KostFinder.Application.Services;

/// <summary>
///     Composes the Kost Owner dashboard metrics from the kost and review repositories, scoped to the
///     authenticated owner.
/// </summary>
public class OwnerDashboardService(
    IKostRepository kostRepository,
    IReviewRepository reviewRepository,
    ICurrentUserService currentUserService
) : IOwnerDashboardService
{
    private const int KostPreviewLimit = 4;
    private const int ReviewPreviewLimit = 4;

    public async Task<ServiceResult<OwnerDashboardResponseDto>> GetOwnerDashboardAsync(
        CancellationToken cancellationToken = default
    )
    {
        if (currentUserService.UserId is not { } ownerId)
        {
            return ServiceResult<OwnerDashboardResponseDto>.Failure(
                "An authenticated Kost Owner is required to view the owner dashboard.",
                ServiceErrorType.Unauthorized
            );
        }

        var kostSummary = await kostRepository.GetManageSummaryAsync(ownerId, cancellationToken);
        var reviewStats = await reviewRepository.GetOwnerReviewStatsAsync(
            ownerId,
            cancellationToken
        );
        var kosts = await kostRepository.GetOwnerDashboardKostsAsync(
            ownerId,
            KostPreviewLimit,
            cancellationToken
        );
        var recentReviews = await reviewRepository.GetRecentByOwnerAsync(
            ownerId,
            ReviewPreviewLimit,
            cancellationToken
        );

        var response = new OwnerDashboardResponseDto
        {
            Summary = new OwnerDashboardSummaryDto(
                TotalKosts: kostSummary.TotalKosts,
                PublicCount: kostSummary.PublicCount,
                PrivateCount: kostSummary.PrivateCount,
                TotalRooms: kostSummary.TotalRooms,
                AvailableRooms: kostSummary.AvailableRooms,
                OccupiedRooms: kostSummary.TotalRooms - kostSummary.AvailableRooms,
                AverageRating: reviewStats.AverageRating,
                ReviewCount: reviewStats.ReviewCount
            ),
            Kosts = kosts,
            RecentReviews = recentReviews,
        };

        return ServiceResult<OwnerDashboardResponseDto>.Success(
            response,
            "Owner dashboard retrieved successfully."
        );
    }
}
