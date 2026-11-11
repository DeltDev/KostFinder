using FluentAssertions;
using KostFinder.API.Controllers;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Rooms;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace KostFinder.Tests.Controllers;

[TestFixture]
public class RoomsControllerTests
{
    private Mock<IRoomService> _roomServiceMock = null!;
    private RoomsController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _roomServiceMock = new Mock<IRoomService>();
        _controller = new RoomsController(_roomServiceMock.Object);
    }

    [Test]
    public async Task Create_ValidRequest_ReturnsCreatedWithRoomDetailResponseDto()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var request = new CreateRoomRequestDto { Name = "Deluxe AC" };
        var responseDto = new RoomDetailResponseDto { Id = roomId, KostId = kostId, Name = "Deluxe AC" };

        _roomServiceMock
            .Setup(s => s.CreateAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Success(responseDto, "Room created successfully."));

        // Act
        var result = await _controller.Create(kostId, request, CancellationToken.None);

        // Assert
        var createdResult = result.Should().BeOfType<CreatedResult>().Subject;
        createdResult.StatusCode.Should().Be(StatusCodes.Status201Created);
        createdResult.Location.Should().Be($"/api/Kosts/{kostId}/Rooms/{roomId}");
        createdResult.Value.Should().BeEquivalentTo(responseDto);
    }

    [Test]
    public async Task Create_ValidationFailure_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new CreateRoomRequestDto();
        _roomServiceMock
            .Setup(s => s.CreateAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Failure(
                ["Room name is required."],
                "Validation failed.",
                ServiceErrorType.Validation));

        // Act
        var result = await _controller.Create(kostId, request, CancellationToken.None);

        // Assert
        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Validation failed.");
    }

    [Test]
    public async Task Create_UnauthorizedFailure_ReturnsUnauthorizedWithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new CreateRoomRequestDto();
        _roomServiceMock
            .Setup(s => s.CreateAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Failure(
                "Authentication is required.",
                ServiceErrorType.Unauthorized));

        // Act
        var result = await _controller.Create(kostId, request, CancellationToken.None);

        // Assert
        var unauthorized = result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        unauthorized.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Authentication is required.");
    }

    [Test]
    public async Task Create_ForbiddenFailure_Returns403WithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new CreateRoomRequestDto();
        _roomServiceMock
            .Setup(s => s.CreateAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Failure(
                "Forbidden.",
                ServiceErrorType.Forbidden));

        // Act
        var result = await _controller.Create(kostId, request, CancellationToken.None);

        // Assert
        var forbidden = result.Should().BeOfType<ObjectResult>().Subject;
        forbidden.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        forbidden.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Forbidden.");
    }

    [Test]
    public async Task Create_NotFoundFailure_ReturnsNotFoundWithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new CreateRoomRequestDto();
        _roomServiceMock
            .Setup(s => s.CreateAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Failure(
                "Kost not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.Create(kostId, request, CancellationToken.None);

        // Assert
        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Kost not found.");
    }

    [Test]
    public async Task Create_ConflictFailure_ReturnsConflictWithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new CreateRoomRequestDto();
        _roomServiceMock
            .Setup(s => s.CreateAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Failure(
                "Duplicate room name.",
                ServiceErrorType.Conflict));

        // Act
        var result = await _controller.Create(kostId, request, CancellationToken.None);

        // Assert
        var conflict = result.Should().BeOfType<ConflictObjectResult>().Subject;
        conflict.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Duplicate room name.");
    }

    [Test]
    public void Create_ActionAuthorizationAttribute_AllowsKostOwnerHumanResourcesAndAdmin()
    {
        // Arrange
        var method = typeof(RoomsController).GetMethod(nameof(RoomsController.Create));

        // Act
        var authorizeAttribute = method?.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be(
            $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}");
    }

    [Test]
    public void Controller_RouteAttribute_UsesNestedKostControllerTemplate()
    {
        // Act
        var routeAttribute = typeof(RoomsController)
            .GetCustomAttributes(typeof(RouteAttribute), true)
            .Cast<RouteAttribute>()
            .SingleOrDefault();

        // Assert
        routeAttribute.Should().NotBeNull();
        routeAttribute!.Template.Should().Be("api/Kosts/{kostId:guid}/[controller]");
    }
}
