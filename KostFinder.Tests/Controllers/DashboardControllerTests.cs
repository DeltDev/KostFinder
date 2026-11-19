using System.Reflection;
using FluentAssertions;
using KostFinder.API.Controllers;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Dashboard;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace KostFinder.Tests.Controllers;

[TestFixture]
public class DashboardControllerTests
{
    private Mock<IAdminDashboardService> _adminDashboardServiceMock = null!;
    private Mock<IHrDashboardService> _hrDashboardServiceMock = null!;
    private Mock<IOwnerDashboardService> _ownerDashboardServiceMock = null!;
    private DashboardController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _adminDashboardServiceMock = new Mock<IAdminDashboardService>();
        _hrDashboardServiceMock = new Mock<IHrDashboardService>();
        _ownerDashboardServiceMock = new Mock<IOwnerDashboardService>();
        _controller = new DashboardController(
            _adminDashboardServiceMock.Object,
            _hrDashboardServiceMock.Object,
            _ownerDashboardServiceMock.Object
        );
    }

    [Test]
    public void GetAdminDashboard_HttpGetAndAuthorizeAttributes_MatchExpectedRouteAndRoles()
    {
        // Arrange
        var method = typeof(DashboardController).GetMethod(
            nameof(DashboardController.GetAdminDashboard)
        );
        var httpGetAttribute = method?.GetCustomAttributes(typeof(HttpGetAttribute), true)
            .Cast<HttpGetAttribute>()
            .SingleOrDefault();
        var authorizeAttribute = method?.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        httpGetAttribute.Should().NotBeNull();
        httpGetAttribute!.Template.Should().Be("admin");
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be(nameof(UserRole.Admin));
    }

    [Test]
    public async Task GetAdminDashboard_ServiceSucceeds_ReturnsOkWithDashboard()
    {
        // Arrange
        var dashboard = new AdminDashboardResponseDto
        {
            Users = new AdminDashboardUsersDto(
                TotalUsers: 128,
                NewUsersThisMonth: 7,
                UserCount: 96,
                KostOwnerCount: 22,
                HumanResourcesCount: 6,
                AdminCount: 4
            ),
            Kosts = new AdminDashboardKostsDto(
                TotalKosts: 48,
                PublicCount: 39,
                PrivateCount: 9,
                UnassignedCount: 5
            ),
            Offices = new AdminDashboardOfficesDto(
                TotalOffices: 3,
                ActiveOffices: 2,
                InactiveOffices: 1,
                TotalCities: 3
            ),
            Facilities = new AdminDashboardFacilitiesDto(TotalFacilities: 24),
            Reviews = new AdminDashboardReviewsDto(LowRatingLast30Days: 6),
            RecentUsers =
            [
                new AdminDashboardRecentUserDto(
                    Id: Guid.NewGuid(),
                    FullName: "Nadia Kusuma",
                    Email: "nadia.kusuma@example.com",
                    Role: UserRole.User,
                    CreatedAt: new DateTime(2026, 11, 18, 9, 30, 0, DateTimeKind.Utc)
                ),
            ],
        };

        _adminDashboardServiceMock
            .Setup(service =>
                service.GetAdminDashboardAsync(It.IsAny<CancellationToken>())
            )
            .ReturnsAsync(
                ServiceResult<AdminDashboardResponseDto>.Success(
                    dashboard,
                    "Admin dashboard retrieved successfully."
                )
            );

        // Act
        var result = await _controller.GetAdminDashboard(CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().BeSameAs(dashboard);

        _adminDashboardServiceMock.Verify(
            service => service.GetAdminDashboardAsync(It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Test]
    public async Task GetAdminDashboard_ServiceFails_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        _adminDashboardServiceMock
            .Setup(service =>
                service.GetAdminDashboardAsync(It.IsAny<CancellationToken>())
            )
            .ReturnsAsync(
                ServiceResult<AdminDashboardResponseDto>.Failure(
                    "Admin dashboard could not be retrieved.",
                    ServiceErrorType.Validation
                )
            );

        // Act
        var result = await _controller.GetAdminDashboard(CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.Value.Should().BeOfType<ErrorResponse>();
        var errorResponse = badRequestResult.Value as ErrorResponse;
        errorResponse!.Message.Should().Be("Admin dashboard could not be retrieved.");
    }

    [Test]
    public void GetHrDashboard_HttpGetAndAuthorizeAttributes_MatchExpectedRouteAndRoles()
    {
        // Arrange
        var method = typeof(DashboardController).GetMethod(
            nameof(DashboardController.GetHrDashboard)
        );
        var httpGetAttribute = method?.GetCustomAttributes(typeof(HttpGetAttribute), true)
            .Cast<HttpGetAttribute>()
            .SingleOrDefault();
        var authorizeAttribute = method?.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        httpGetAttribute.Should().NotBeNull();
        httpGetAttribute!.Template.Should().Be("hr");
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be(nameof(UserRole.HumanResources));
    }

    [Test]
    public async Task GetHrDashboard_ServiceSucceeds_ReturnsOkWithDashboard()
    {
        // Arrange
        var dashboard = new HrDashboardResponseDto
        {
            Summary = new HrDashboardSummaryDto(
                TotalKosts: 48,
                PublicCount: 39,
                PrivateCount: 9,
                UnassignedCount: 5,
                TotalRooms: 214,
                AvailableRooms: 126,
                LowRatingLast30Days: 6,
                RecommendedCount: 2
            ),
            Recommendations =
            [
                new HrDashboardRecommendationDto(
                    Id: Guid.NewGuid(),
                    Name: "Kost Griya Salatiga",
                    Area: "Salatiga",
                    DistanceKm: 1.2m,
                    AvailableRooms: 6,
                    MonthlyPrice: 1450000m,
                    Rating: 4.8m
                ),
            ],
            LowRatingReviews =
            [
                new HrDashboardLowRatingReviewDto(
                    Id: Guid.NewGuid(),
                    ReviewerName: "Sari Wulandari",
                    KostName: "Kost Banyu Biru",
                    Rating: 2,
                    Comment: "Wi-Fi sering terputus.",
                    CreatedAt: new DateTime(2026, 11, 18, 9, 30, 0, DateTimeKind.Utc)
                ),
            ],
        };

        _hrDashboardServiceMock
            .Setup(service => service.GetHrDashboardAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                ServiceResult<HrDashboardResponseDto>.Success(
                    dashboard,
                    "HR dashboard retrieved successfully."
                )
            );

        // Act
        var result = await _controller.GetHrDashboard(CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().BeSameAs(dashboard);

        _hrDashboardServiceMock.Verify(
            service => service.GetHrDashboardAsync(It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Test]
    public async Task GetHrDashboard_ServiceFails_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        _hrDashboardServiceMock
            .Setup(service => service.GetHrDashboardAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                ServiceResult<HrDashboardResponseDto>.Failure(
                    "HR dashboard could not be retrieved.",
                    ServiceErrorType.Validation
                )
            );

        // Act
        var result = await _controller.GetHrDashboard(CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.Value.Should().BeOfType<ErrorResponse>();
        var errorResponse = badRequestResult.Value as ErrorResponse;
        errorResponse!.Message.Should().Be("HR dashboard could not be retrieved.");
    }

    [Test]
    public void GetOwnerDashboard_HttpGetAndAuthorizeAttributes_MatchExpectedRouteAndRoles()
    {
        // Arrange
        var method = typeof(DashboardController).GetMethod(
            nameof(DashboardController.GetOwnerDashboard)
        );
        var httpGetAttribute = method?.GetCustomAttributes(typeof(HttpGetAttribute), true)
            .Cast<HttpGetAttribute>()
            .SingleOrDefault();
        var authorizeAttribute = method?.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        httpGetAttribute.Should().NotBeNull();
        httpGetAttribute!.Template.Should().Be("owner");
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be(nameof(UserRole.KostOwner));
    }

    [Test]
    public async Task GetOwnerDashboard_ServiceSucceeds_ReturnsOkWithDashboard()
    {
        // Arrange
        var dashboard = new OwnerDashboardResponseDto
        {
            Summary = new OwnerDashboardSummaryDto(
                TotalKosts: 4,
                PublicCount: 3,
                PrivateCount: 1,
                TotalRooms: 28,
                AvailableRooms: 14,
                OccupiedRooms: 14,
                AverageRating: 4.6m,
                ReviewCount: 18
            ),
            Kosts =
            [
                new OwnerDashboardKostDto(
                    Id: Guid.NewGuid(),
                    Name: "Kost Griya Salatiga",
                    Address: "Jl. Diponegoro No. 42, Salatiga",
                    Status: PublicationStatus.Public,
                    AvailableRooms: 6,
                    TotalRooms: 10,
                    MonthlyPrice: 1450000m
                ),
            ],
            RecentReviews =
            [
                new OwnerDashboardReviewDto(
                    Id: Guid.NewGuid(),
                    ReviewerName: "Ratna Puspita",
                    KostName: "Kost Griya Salatiga",
                    Rating: 5,
                    Comment: "Kamar bersih dan pemilik responsif.",
                    CreatedAt: new DateTime(2026, 11, 18, 9, 30, 0, DateTimeKind.Utc)
                ),
            ],
        };

        _ownerDashboardServiceMock
            .Setup(service => service.GetOwnerDashboardAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                ServiceResult<OwnerDashboardResponseDto>.Success(
                    dashboard,
                    "Owner dashboard retrieved successfully."
                )
            );

        // Act
        var result = await _controller.GetOwnerDashboard(CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().BeSameAs(dashboard);

        _ownerDashboardServiceMock.Verify(
            service => service.GetOwnerDashboardAsync(It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Test]
    public async Task GetOwnerDashboard_ServiceFails_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        _ownerDashboardServiceMock
            .Setup(service => service.GetOwnerDashboardAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                ServiceResult<OwnerDashboardResponseDto>.Failure(
                    "Owner dashboard could not be retrieved.",
                    ServiceErrorType.Unauthorized
                )
            );

        // Act
        var result = await _controller.GetOwnerDashboard(CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.Value.Should().BeOfType<ErrorResponse>();
        var errorResponse = badRequestResult.Value as ErrorResponse;
        errorResponse!.Message.Should().Be("Owner dashboard could not be retrieved.");
    }
}
