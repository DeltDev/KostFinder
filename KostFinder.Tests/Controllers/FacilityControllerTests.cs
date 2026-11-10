using FluentAssertions;
using KostFinder.API.Controllers;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Facilities;
using KostFinder.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace KostFinder.Tests.Controllers;

[TestFixture]
public class FacilityControllerTests
{
    private Mock<IFacilityService> _facilityServiceMock = null!;
    private FacilityController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _facilityServiceMock = new Mock<IFacilityService>();
        _controller = new FacilityController(_facilityServiceMock.Object);
    }

    [Test]
    public async Task GetAllFacilitiesAsync_ServiceSucceeds_ReturnsOkWithGroups()
    {
        // Arrange
        var groups = CreateGroups();
        _facilityServiceMock
            .Setup(service => service.GetFacilitiesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<FacilityCategoryGroupDto>>.Success(groups));

        // Act
        var result = await _controller.GetAllFacilitiesAsync(CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(groups);
    }

    [Test]
    public async Task GetAllFacilitiesAsync_NoFacilitiesExist_ReturnsOkWithEmptyList()
    {
        // Arrange
        var groups = Array.Empty<FacilityCategoryGroupDto>();
        _facilityServiceMock
            .Setup(service => service.GetFacilitiesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<FacilityCategoryGroupDto>>.Success(groups));

        // Act
        var result = await _controller.GetAllFacilitiesAsync(CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeAssignableTo<IReadOnlyList<FacilityCategoryGroupDto>>()
            .Which.Should().BeEmpty();
    }

    [Test]
    public async Task GetAllFacilitiesAsync_ServiceFails_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        _facilityServiceMock
            .Setup(service => service.GetFacilitiesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<FacilityCategoryGroupDto>>.Failure("Facilities unavailable."));

        // Act
        var result = await _controller.GetAllFacilitiesAsync(CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badRequestResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Facilities unavailable.");
    }

    [Test]
    public async Task GetAllFacilitiesAsync_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        _facilityServiceMock
            .Setup(service => service.GetFacilitiesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<FacilityCategoryGroupDto>>.Success(CreateGroups()));

        // Act
        await _controller.GetAllFacilitiesAsync(cancellationTokenSource.Token);

        // Assert
        _facilityServiceMock.Verify(
            service => service.GetFacilitiesAsync(cancellationTokenSource.Token),
            Times.Once);
    }

    [Test]
    public void GetAllFacilitiesAsync_ActionIsDecorated_AllowsAnonymousAccess()
    {
        // Arrange
        var action = typeof(FacilityController)
            .GetMethod(nameof(FacilityController.GetAllFacilitiesAsync));

        // Act
        var allowAnonymousAttribute = action?.GetCustomAttributes(typeof(AllowAnonymousAttribute), true);

        // Assert
        action.Should().NotBeNull();
        allowAnonymousAttribute.Should().NotBeEmpty();
    }

    [Test]
    public void FacilityController_RouteIsSet_ServesApiFacilities()
    {
        // Arrange
        var routeAttribute = typeof(FacilityController)
            .GetCustomAttributes(typeof(RouteAttribute), true)
            .Cast<RouteAttribute>()
            .SingleOrDefault();

        // Act
        var route = routeAttribute?.Template;

        // Assert
        route.Should().Be("api/facilities");
    }

    private static IReadOnlyList<FacilityCategoryGroupDto> CreateGroups()
    {
        return
        [
            new FacilityCategoryGroupDto
            {
                Category = "Room",
                Facilities =
                [
                    new FacilityDto { Id = 1, Name = "AC", IconName = "air-vent" }
                ]
            },
            new FacilityCategoryGroupDto
            {
                Category = "Shared",
                Facilities =
                [
                    new FacilityDto { Id = 3, Name = "Wi-Fi", IconName = "wifi" }
                ]
            }
        ];
    }
}
