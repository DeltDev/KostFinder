using FluentAssertions;
using KostFinder.Application.Common.Models;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Application.DTOs.Offices;
using KostFinder.Application.DTOs.Users;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Services;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using Moq;

namespace KostFinder.Tests.Application.Dashboard;

[TestFixture]
public class AdminDashboardServiceTests
{
    private Mock<IUserRepository> _userRepositoryMock = null!;
    private Mock<IKostRepository> _kostRepositoryMock = null!;
    private Mock<IOfficeRepository> _officeRepositoryMock = null!;
    private Mock<IFacilityRepository> _facilityRepositoryMock = null!;
    private Mock<IReviewRepository> _reviewRepositoryMock = null!;
    private AdminDashboardService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _kostRepositoryMock = new Mock<IKostRepository>();
        _officeRepositoryMock = new Mock<IOfficeRepository>();
        _facilityRepositoryMock = new Mock<IFacilityRepository>();
        _reviewRepositoryMock = new Mock<IReviewRepository>();

        _service = new AdminDashboardService(
            _userRepositoryMock.Object,
            _kostRepositoryMock.Object,
            _officeRepositoryMock.Object,
            _facilityRepositoryMock.Object,
            _reviewRepositoryMock.Object
        );
    }

    [Test]
    public async Task GetAdminDashboardAsync_DashboardDataAvailable_ReturnsAggregatedMetrics()
    {
        // Arrange
        var createdAt = new DateTime(2026, 11, 10, 8, 0, 0, DateTimeKind.Utc);
        var userId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();

        _userRepositoryMock
            .Setup(repository => repository.GetSummaryAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserSummaryDto(128, 96, 22, 6, 4));
        _userRepositoryMock
            .Setup(repository =>
                repository.CountCreatedSinceAsync(
                    It.Is<DateTime>(since =>
                        since.Day == 1
                        && since.Hour == 0
                        && since.Minute == 0
                        && since.Second == 0
                        && since.Kind == DateTimeKind.Utc
                    ),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(7);
        _userRepositoryMock
            .Setup(repository =>
                repository.GetAllAsync(
                    It.Is<UserFilterQueryDto>(query =>
                        query.PageNumber == 1 && query.PageSize == 4
                    ),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(
                new PagedResult<User>
                {
                    Items =
                    [
                        new User
                        {
                            Id = userId,
                            FullName = "Nadia Kusuma",
                            Email = "nadia.kusuma@example.com",
                            Role = UserRole.User,
                            CreatedAt = createdAt,
                        },
                        new User
                        {
                            Id = ownerId,
                            FullName = "Bagas Prasetyo",
                            Email = "bagas.prasetyo@example.com",
                            Role = UserRole.KostOwner,
                            CreatedAt = createdAt.AddDays(-1),
                        },
                    ],
                    PageNumber = 1,
                    PageSize = 4,
                    TotalCount = 2,
                }
            );
        _kostRepositoryMock
            .Setup(repository =>
                repository.GetManageSummaryAsync(
                    It.IsAny<Guid?>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(new ManageKostSummaryDto(48, 39, 9, 5, 214, 126));
        _officeRepositoryMock
            .Setup(repository => repository.GetSummaryAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new OfficeSummaryDto(3, 2, 3));
        _facilityRepositoryMock
            .Setup(repository => repository.CountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(24);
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

        // Act
        var result = await _service.GetAdminDashboardAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("Admin dashboard retrieved successfully.");
        result.Data.Should().NotBeNull();
        result.Data!.Users.Should().BeEquivalentTo(
            new
            {
                TotalUsers = 128,
                NewUsersThisMonth = 7,
                UserCount = 96,
                KostOwnerCount = 22,
                HumanResourcesCount = 6,
                AdminCount = 4,
            }
        );
        result.Data.Kosts.Should().BeEquivalentTo(
            new
            {
                TotalKosts = 48,
                PublicCount = 39,
                PrivateCount = 9,
                UnassignedCount = 5,
            }
        );
        result.Data.Offices.Should().BeEquivalentTo(
            new
            {
                TotalOffices = 3,
                ActiveOffices = 2,
                InactiveOffices = 1,
                TotalCities = 3,
            }
        );
        result.Data.Facilities.TotalFacilities.Should().Be(24);
        result.Data.Reviews.LowRatingLast30Days.Should().Be(6);
        result.Data.RecentUsers.Should().HaveCount(2);
        result.Data.RecentUsers[0].Should().BeEquivalentTo(
            new
            {
                Id = userId,
                FullName = "Nadia Kusuma",
                Email = "nadia.kusuma@example.com",
                Role = UserRole.User,
                CreatedAt = createdAt,
            }
        );
        result.Data.RecentUsers[1].Should().BeEquivalentTo(
            new
            {
                Id = ownerId,
                FullName = "Bagas Prasetyo",
                Email = "bagas.prasetyo@example.com",
                Role = UserRole.KostOwner,
                CreatedAt = createdAt.AddDays(-1),
            }
        );
    }

    [Test]
    public async Task GetAdminDashboardAsync_NoDashboardData_ReturnsZeroedMetricsAndEmptyRecentUsers()
    {
        // Arrange
        _userRepositoryMock
            .Setup(repository => repository.GetSummaryAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserSummaryDto(0, 0, 0, 0, 0));
        _userRepositoryMock
            .Setup(repository =>
                repository.CountCreatedSinceAsync(
                    It.IsAny<DateTime>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(0);
        _userRepositoryMock
            .Setup(repository =>
                repository.GetAllAsync(
                    It.IsAny<UserFilterQueryDto>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(
                new PagedResult<User>
                {
                    PageNumber = 1,
                    PageSize = 4,
                    TotalCount = 0,
                }
            );
        _kostRepositoryMock
            .Setup(repository =>
                repository.GetManageSummaryAsync(
                    It.IsAny<Guid?>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(new ManageKostSummaryDto());
        _officeRepositoryMock
            .Setup(repository => repository.GetSummaryAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new OfficeSummaryDto());
        _facilityRepositoryMock
            .Setup(repository => repository.CountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        _reviewRepositoryMock
            .Setup(repository =>
                repository.CountLowRatedSinceAsync(
                    It.IsAny<int>(),
                    It.IsAny<DateTime>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(0);

        // Act
        var result = await _service.GetAdminDashboardAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Users.Should().BeEquivalentTo(
            new
            {
                TotalUsers = 0,
                NewUsersThisMonth = 0,
                UserCount = 0,
                KostOwnerCount = 0,
                HumanResourcesCount = 0,
                AdminCount = 0,
            }
        );
        result.Data.Kosts.TotalKosts.Should().Be(0);
        result.Data.Offices.InactiveOffices.Should().Be(0);
        result.Data.Facilities.TotalFacilities.Should().Be(0);
        result.Data.Reviews.LowRatingLast30Days.Should().Be(0);
        result.Data.RecentUsers.Should().BeEmpty();
    }
}
