using FluentAssertions;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Dashboard;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Application.Services;
using KostFinder.Domain.Enums;
using Moq;

namespace KostFinder.Tests.Application.Dashboard;

[TestFixture]
public class OwnerDashboardServiceTests
{
    private static readonly Guid OwnerId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

    private Mock<IKostRepository> _kostRepositoryMock = null!;
    private Mock<IReviewRepository> _reviewRepositoryMock = null!;
    private Mock<ICurrentUserService> _currentUserServiceMock = null!;
    private OwnerDashboardService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _kostRepositoryMock = new Mock<IKostRepository>();
        _reviewRepositoryMock = new Mock<IReviewRepository>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _currentUserServiceMock.SetupGet(service => service.UserId).Returns(OwnerId);

        _service = new OwnerDashboardService(
            _kostRepositoryMock.Object,
            _reviewRepositoryMock.Object,
            _currentUserServiceMock.Object
        );
    }

    [Test]
    public async Task GetOwnerDashboardAsync_OwnerHasData_ReturnsMetricsScopedToOwner()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var reviewId = Guid.NewGuid();
        var reviewCreatedAt = new DateTime(2026, 11, 18, 9, 30, 0, DateTimeKind.Utc);

        _kostRepositoryMock
            .Setup(repository =>
                repository.GetManageSummaryAsync(OwnerId, It.IsAny<CancellationToken>())
            )
            .ReturnsAsync(new ManageKostSummaryDto(4, 3, 1, 0, 28, 14));
        _reviewRepositoryMock
            .Setup(repository =>
                repository.GetOwnerReviewStatsAsync(OwnerId, It.IsAny<CancellationToken>())
            )
            .ReturnsAsync(new OwnerDashboardReviewStatsDto(ReviewCount: 18, AverageRating: 4.6m));
        _kostRepositoryMock
            .Setup(repository =>
                repository.GetOwnerDashboardKostsAsync(
                    OwnerId,
                    4,
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(
            [
                new OwnerDashboardKostDto(
                    Id: kostId,
                    Name: "Kost Griya Salatiga",
                    Address: "Jl. Diponegoro No. 42, Salatiga",
                    Status: PublicationStatus.Public,
                    AvailableRooms: 6,
                    TotalRooms: 10,
                    MonthlyPrice: 1450000m
                ),
            ]
            );
        _reviewRepositoryMock
            .Setup(repository =>
                repository.GetRecentByOwnerAsync(OwnerId, 4, It.IsAny<CancellationToken>())
            )
            .ReturnsAsync(
            [
                new OwnerDashboardReviewDto(
                    Id: reviewId,
                    ReviewerName: "Ratna Puspita",
                    KostName: "Kost Griya Salatiga",
                    Rating: 5,
                    Comment: "Kamar bersih dan pemilik responsif.",
                    CreatedAt: reviewCreatedAt
                ),
            ]
            );

        // Act
        var result = await _service.GetOwnerDashboardAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("Owner dashboard retrieved successfully.");
        result.Data.Should().NotBeNull();
        result.Data!.Summary.Should().BeEquivalentTo(
            new
            {
                TotalKosts = 4,
                PublicCount = 3,
                PrivateCount = 1,
                TotalRooms = 28,
                AvailableRooms = 14,
                OccupiedRooms = 14,
                AverageRating = 4.6m,
                ReviewCount = 18,
            }
        );
        result.Data.Kosts.Should().ContainSingle();
        result.Data.Kosts[0].Should().BeEquivalentTo(
            new
            {
                Id = kostId,
                Name = "Kost Griya Salatiga",
                Address = "Jl. Diponegoro No. 42, Salatiga",
                Status = PublicationStatus.Public,
                AvailableRooms = 6,
                TotalRooms = 10,
                MonthlyPrice = 1450000m,
            }
        );
        result.Data.RecentReviews.Should().ContainSingle();
        result.Data.RecentReviews[0].Should().BeEquivalentTo(
            new
            {
                Id = reviewId,
                ReviewerName = "Ratna Puspita",
                KostName = "Kost Griya Salatiga",
                Rating = 5,
                Comment = "Kamar bersih dan pemilik responsif.",
                CreatedAt = reviewCreatedAt,
            }
        );

        _kostRepositoryMock.Verify(
            repository =>
                repository.GetOwnerDashboardKostsAsync(
                    OwnerId,
                    4,
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
        _reviewRepositoryMock.Verify(
            repository =>
                repository.GetRecentByOwnerAsync(OwnerId, 4, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Test]
    public async Task GetOwnerDashboardAsync_OwnerHasNoData_ReturnsZeroedMetricsAndEmptyWidgets()
    {
        // Arrange
        _kostRepositoryMock
            .Setup(repository =>
                repository.GetManageSummaryAsync(OwnerId, It.IsAny<CancellationToken>())
            )
            .ReturnsAsync(new ManageKostSummaryDto());
        _reviewRepositoryMock
            .Setup(repository =>
                repository.GetOwnerReviewStatsAsync(OwnerId, It.IsAny<CancellationToken>())
            )
            .ReturnsAsync(new OwnerDashboardReviewStatsDto());
        _kostRepositoryMock
            .Setup(repository =>
                repository.GetOwnerDashboardKostsAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync([]);
        _reviewRepositoryMock
            .Setup(repository =>
                repository.GetRecentByOwnerAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync([]);

        // Act
        var result = await _service.GetOwnerDashboardAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Summary.TotalKosts.Should().Be(0);
        result.Data.Summary.PublicCount.Should().Be(0);
        result.Data.Summary.PrivateCount.Should().Be(0);
        result.Data.Summary.TotalRooms.Should().Be(0);
        result.Data.Summary.AvailableRooms.Should().Be(0);
        result.Data.Summary.OccupiedRooms.Should().Be(0);
        result.Data.Summary.AverageRating.Should().Be(0m);
        result.Data.Summary.ReviewCount.Should().Be(0);
        result.Data.Kosts.Should().BeEmpty();
        result.Data.RecentReviews.Should().BeEmpty();
    }

    [Test]
    public async Task GetOwnerDashboardAsync_UserNotAuthenticated_ReturnsUnauthorized()
    {
        // Arrange
        _currentUserServiceMock.SetupGet(service => service.UserId).Returns((Guid?)null);

        // Act
        var result = await _service.GetOwnerDashboardAsync();

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Unauthorized);
        result.Data.Should().BeNull();

        _kostRepositoryMock.Verify(
            repository =>
                repository.GetManageSummaryAsync(
                    It.IsAny<Guid?>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Never
        );
        _reviewRepositoryMock.Verify(
            repository =>
                repository.GetRecentByOwnerAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Never
        );
    }
}
