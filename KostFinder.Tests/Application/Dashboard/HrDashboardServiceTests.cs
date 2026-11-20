using FluentAssertions;
using KostFinder.Application.DTOs.Dashboard;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Application.DTOs.Reviews;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Services;
using Moq;

namespace KostFinder.Tests.Application.Dashboard;

[TestFixture]
public class HrDashboardServiceTests
{
    private Mock<IKostRepository> _kostRepositoryMock = null!;
    private Mock<IReviewRepository> _reviewRepositoryMock = null!;
    private HrDashboardService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _kostRepositoryMock = new Mock<IKostRepository>();
        _reviewRepositoryMock = new Mock<IReviewRepository>();

        _service = new HrDashboardService(
            _kostRepositoryMock.Object,
            _reviewRepositoryMock.Object
        );
    }

    [Test]
    public async Task GetHrDashboardAsync_DashboardDataAvailable_ReturnsAggregatedMetrics()
    {
        // Arrange
        var recommendationId = Guid.NewGuid();
        var reviewId = Guid.NewGuid();
        var reviewCreatedAt = new DateTime(2026, 11, 18, 9, 30, 0, DateTimeKind.Utc);

        _kostRepositoryMock
            .Setup(repository =>
                repository.GetManageSummaryAsync(
                    It.IsAny<Guid?>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(new ManageKostSummaryDto(48, 39, 9, 5, 214, 126));
        _kostRepositoryMock
            .Setup(repository => repository.CountRecommendedAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);
        _kostRepositoryMock
            .Setup(repository =>
                repository.GetHrRecommendedAsync(3, It.IsAny<CancellationToken>())
            )
            .ReturnsAsync(
            [
                new HrDashboardRecommendationDto(
                    Id: recommendationId,
                    Name: "Kost Griya Salatiga",
                    Area: "Salatiga",
                    DistanceKm: 1.2m,
                    AvailableRooms: 6,
                    MonthlyPrice: 1450000m,
                    Rating: 4.8m
                ),
            ]
            );
        _reviewRepositoryMock
            .Setup(repository =>
                repository.CountLowRatedSinceAsync(
                    2,
                    It.Is<DateTime>(since =>
                        since >= DateTime.UtcNow.AddDays(-31)
                        && since <= DateTime.UtcNow.AddDays(-29)
                    ),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(6);
        _reviewRepositoryMock
            .Setup(repository =>
                repository.GetRecentLowRatedAsync(
                    2,
                    It.Is<DateTime>(since =>
                        since >= DateTime.UtcNow.AddDays(-31)
                        && since <= DateTime.UtcNow.AddDays(-29)
                    ),
                    3,
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(
            [
                new ReviewDto
                {
                    Id = reviewId,
                    UserName = "Sari Wulandari",
                    KostName = "Kost Banyu Biru",
                    Rating = 2,
                    Comment = "Wi-Fi sering terputus.",
                    CreatedAt = reviewCreatedAt,
                },
            ]
            );

        // Act
        var result = await _service.GetHrDashboardAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("HR dashboard retrieved successfully.");
        result.Data.Should().NotBeNull();
        result.Data!.Summary.Should().BeEquivalentTo(
            new
            {
                TotalKosts = 48,
                PublicCount = 39,
                PrivateCount = 9,
                UnassignedCount = 5,
                TotalRooms = 214,
                AvailableRooms = 126,
                LowRatingLast30Days = 6,
                RecommendedCount = 2,
            }
        );
        result.Data.Recommendations.Should().ContainSingle();
        result.Data.Recommendations[0].Should().BeEquivalentTo(
            new
            {
                Id = recommendationId,
                Name = "Kost Griya Salatiga",
                Area = "Salatiga",
                DistanceKm = 1.2m,
                AvailableRooms = 6,
                MonthlyPrice = 1450000m,
                Rating = 4.8m,
            }
        );
        result.Data.LowRatingReviews.Should().ContainSingle();
        result.Data.LowRatingReviews[0].Should().BeEquivalentTo(
            new
            {
                Id = reviewId,
                ReviewerName = "Sari Wulandari",
                KostName = "Kost Banyu Biru",
                Rating = 2,
                Comment = "Wi-Fi sering terputus.",
                CreatedAt = reviewCreatedAt,
            }
        );

        _kostRepositoryMock.Verify(
            repository => repository.GetHrRecommendedAsync(3, It.IsAny<CancellationToken>()),
            Times.Once
        );
        _reviewRepositoryMock.Verify(
            repository =>
                repository.GetRecentLowRatedAsync(
                    2,
                    It.IsAny<DateTime>(),
                    3,
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
    }

    [Test]
    public async Task GetHrDashboardAsync_NoDashboardData_ReturnsZeroedMetricsAndEmptyWidgets()
    {
        // Arrange
        _kostRepositoryMock
            .Setup(repository =>
                repository.GetManageSummaryAsync(
                    It.IsAny<Guid?>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(new ManageKostSummaryDto());
        _kostRepositoryMock
            .Setup(repository => repository.CountRecommendedAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        _kostRepositoryMock
            .Setup(repository =>
                repository.GetHrRecommendedAsync(
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync([]);
        _reviewRepositoryMock
            .Setup(repository =>
                repository.CountLowRatedSinceAsync(
                    It.IsAny<int>(),
                    It.IsAny<DateTime>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(0);
        _reviewRepositoryMock
            .Setup(repository =>
                repository.GetRecentLowRatedAsync(
                    It.IsAny<int>(),
                    It.IsAny<DateTime>(),
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync([]);

        // Act
        var result = await _service.GetHrDashboardAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Summary.TotalKosts.Should().Be(0);
        result.Data.Summary.PublicCount.Should().Be(0);
        result.Data.Summary.PrivateCount.Should().Be(0);
        result.Data.Summary.UnassignedCount.Should().Be(0);
        result.Data.Summary.TotalRooms.Should().Be(0);
        result.Data.Summary.AvailableRooms.Should().Be(0);
        result.Data.Summary.LowRatingLast30Days.Should().Be(0);
        result.Data.Summary.RecommendedCount.Should().Be(0);
        result.Data.Recommendations.Should().BeEmpty();
        result.Data.LowRatingReviews.Should().BeEmpty();
    }
}
