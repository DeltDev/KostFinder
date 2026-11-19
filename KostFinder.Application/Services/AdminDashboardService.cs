using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Dashboard;
using KostFinder.Application.DTOs.Users;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;

namespace KostFinder.Application.Services;

/// <summary>
///     Composes the Administrator dashboard metrics from the existing per-domain repositories.
/// </summary>
public class AdminDashboardService(
    IUserRepository userRepository,
    IKostRepository kostRepository,
    IOfficeRepository officeRepository,
    IFacilityRepository facilityRepository,
    IReviewRepository reviewRepository
) : IAdminDashboardService
{
    private const int RecentUsersCount = 4;
    private const int LowRatingThreshold = 2;
    private const int LowRatingWindowDays = 30;

    public async Task<ServiceResult<AdminDashboardResponseDto>> GetAdminDashboardAsync(
        CancellationToken cancellationToken = default
    )
    {
        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var lowRatingSince = now.AddDays(-LowRatingWindowDays);

        var userSummary = await userRepository.GetSummaryAsync(cancellationToken);
        var newUsersThisMonth = await userRepository.CountCreatedSinceAsync(
            monthStart,
            cancellationToken
        );
        var recentUsers = await userRepository.GetAllAsync(
            new UserFilterQueryDto(PageNumber: 1, PageSize: RecentUsersCount),
            cancellationToken
        );
        var kostSummary = await kostRepository.GetManageSummaryAsync(
            cancellationToken: cancellationToken
        );
        var officeSummary = await officeRepository.GetSummaryAsync(cancellationToken);
        var facilityCount = await facilityRepository.CountAsync(cancellationToken);
        var lowRatingReviewCount = await reviewRepository.CountLowRatedSinceAsync(
            LowRatingThreshold,
            lowRatingSince,
            cancellationToken
        );

        var response = new AdminDashboardResponseDto
        {
            Users = new AdminDashboardUsersDto(
                TotalUsers: userSummary.TotalUsers,
                NewUsersThisMonth: newUsersThisMonth,
                UserCount: userSummary.UserCount,
                KostOwnerCount: userSummary.KostOwnerCount,
                HumanResourcesCount: userSummary.HumanResourcesCount,
                AdminCount: userSummary.AdminCount
            ),
            Kosts = new AdminDashboardKostsDto(
                TotalKosts: kostSummary.TotalKosts,
                PublicCount: kostSummary.PublicCount,
                PrivateCount: kostSummary.PrivateCount,
                UnassignedCount: kostSummary.UnassignedCount
            ),
            Offices = new AdminDashboardOfficesDto(
                TotalOffices: officeSummary.TotalOffices,
                ActiveOffices: officeSummary.ActiveOffices,
                InactiveOffices: officeSummary.TotalOffices - officeSummary.ActiveOffices,
                TotalCities: officeSummary.TotalCities
            ),
            Facilities = new AdminDashboardFacilitiesDto(TotalFacilities: facilityCount),
            Reviews = new AdminDashboardReviewsDto(
                LowRatingLast30Days: lowRatingReviewCount
            ),
            RecentUsers = recentUsers
                .Items.Select(user => new AdminDashboardRecentUserDto(
                    Id: user.Id,
                    FullName: user.FullName,
                    Email: user.Email,
                    Role: user.Role,
                    CreatedAt: user.CreatedAt
                ))
                .ToList(),
        };

        return ServiceResult<AdminDashboardResponseDto>.Success(
            response,
            "Admin dashboard retrieved successfully."
        );
    }
}
