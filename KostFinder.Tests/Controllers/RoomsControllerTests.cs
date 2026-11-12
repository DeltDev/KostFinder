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
    public async Task GetById_ExistingRoom_ReturnsOkWithRoomDetailResponseDto()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var responseDto = new RoomDetailResponseDto { Id = roomId, KostId = Guid.NewGuid(), Name = "Deluxe AC" };

        _roomServiceMock
            .Setup(s => s.GetByIdAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Success(responseDto));

        // Act
        var result = await _controller.GetById(roomId, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeEquivalentTo(responseDto);
    }

    [Test]
    public async Task GetById_EmptyGuid_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        _roomServiceMock
            .Setup(s => s.GetByIdAsync(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Failure(
                "Room ID is required.",
                ServiceErrorType.Validation));

        // Act
        var result = await _controller.GetById(Guid.Empty, CancellationToken.None);

        // Assert
        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Room ID is required.");
    }

    [Test]
    public async Task GetById_NonExistentOrInaccessibleRoom_ReturnsNotFoundWithErrorResponse()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        _roomServiceMock
            .Setup(s => s.GetByIdAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Failure(
                $"Room '{roomId}' was not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.GetById(roomId, CancellationToken.None);

        // Assert
        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be($"Room '{roomId}' was not found.");
    }

    [Test]
    public async Task GetById_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        using var cancellationTokenSource = new CancellationTokenSource();
        _roomServiceMock
            .Setup(s => s.GetByIdAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Success(new RoomDetailResponseDto { Id = roomId }));

        // Act
        await _controller.GetById(roomId, cancellationTokenSource.Token);

        // Assert
        _roomServiceMock.Verify(
            s => s.GetByIdAsync(roomId, cancellationTokenSource.Token),
            Times.Once);
    }

    [Test]
    public void GetById_ActionIsDecorated_AllowsAnonymousAccess()
    {
        // Arrange
        var method = typeof(RoomsController).GetMethod(nameof(RoomsController.GetById));

        // Act
        var allowAnonymousAttribute = method?.GetCustomAttributes(typeof(AllowAnonymousAttribute), true);

        // Assert
        method.Should().NotBeNull();
        allowAnonymousAttribute.Should().NotBeEmpty();
    }

    [Test]
    public void GetById_HttpGetAttribute_UsesAbsoluteRoomsRouteTemplate()
    {
        // Arrange
        var method = typeof(RoomsController).GetMethod(nameof(RoomsController.GetById));

        // Act
        var httpGetAttribute = method?.GetCustomAttributes(typeof(HttpGetAttribute), true)
            .Cast<HttpGetAttribute>()
            .SingleOrDefault();

        // Assert
        httpGetAttribute.Should().NotBeNull();
        httpGetAttribute!.Template.Should().Be("/api/Rooms/{id:guid}");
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

    [Test]
    public async Task UpdateAvailability_ValidRequest_ReturnsOkWithRoomDetailResponseDto()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var request = new UpdateRoomAvailabilityRequestDto { AvailableRooms = 2 };
        var responseDto = new RoomDetailResponseDto { Id = roomId, AvailableRooms = 2 };

        _roomServiceMock
            .Setup(s => s.UpdateAvailabilityAsync(roomId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Success(responseDto, "Room availability updated successfully."));

        // Act
        var result = await _controller.UpdateAvailability(roomId, request, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeEquivalentTo(responseDto);
    }

    [Test]
    public async Task UpdateAvailability_ValidationFailure_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var request = new UpdateRoomAvailabilityRequestDto { AvailableRooms = -1 };
        _roomServiceMock
            .Setup(s => s.UpdateAvailabilityAsync(roomId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Failure(
                ["Available rooms cannot be negative."],
                "Validation failed.",
                ServiceErrorType.Validation));

        // Act
        var result = await _controller.UpdateAvailability(roomId, request, CancellationToken.None);

        // Assert
        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Validation failed.");
    }

    [Test]
    public async Task UpdateAvailability_UnauthorizedFailure_ReturnsUnauthorizedWithErrorResponse()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var request = new UpdateRoomAvailabilityRequestDto { AvailableRooms = 1 };
        _roomServiceMock
            .Setup(s => s.UpdateAvailabilityAsync(roomId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Failure(
                "Authentication is required.",
                ServiceErrorType.Unauthorized));

        // Act
        var result = await _controller.UpdateAvailability(roomId, request, CancellationToken.None);

        // Assert
        var unauthorized = result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        unauthorized.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Authentication is required.");
    }

    [Test]
    public async Task UpdateAvailability_ForbiddenFailure_Returns403WithErrorResponse()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var request = new UpdateRoomAvailabilityRequestDto { AvailableRooms = 1 };
        _roomServiceMock
            .Setup(s => s.UpdateAvailabilityAsync(roomId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Failure(
                "Forbidden.",
                ServiceErrorType.Forbidden));

        // Act
        var result = await _controller.UpdateAvailability(roomId, request, CancellationToken.None);

        // Assert
        var forbidden = result.Should().BeOfType<ObjectResult>().Subject;
        forbidden.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        forbidden.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Forbidden.");
    }

    [Test]
    public async Task UpdateAvailability_NotFoundFailure_ReturnsNotFoundWithErrorResponse()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var request = new UpdateRoomAvailabilityRequestDto { AvailableRooms = 1 };
        _roomServiceMock
            .Setup(s => s.UpdateAvailabilityAsync(roomId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Failure(
                "Room not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.UpdateAvailability(roomId, request, CancellationToken.None);

        // Assert
        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Room not found.");
    }

    [Test]
    public async Task UpdateAvailability_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var request = new UpdateRoomAvailabilityRequestDto { AvailableRooms = 2 };
        using var cancellationTokenSource = new CancellationTokenSource();
        _roomServiceMock
            .Setup(s => s.UpdateAvailabilityAsync(roomId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Success(new RoomDetailResponseDto { Id = roomId }));

        // Act
        await _controller.UpdateAvailability(roomId, request, cancellationTokenSource.Token);

        // Assert
        _roomServiceMock.Verify(
            s => s.UpdateAvailabilityAsync(roomId, request, cancellationTokenSource.Token),
            Times.Once);
    }

    [Test]
    public void UpdateAvailability_HttpPatchAndAuthorizeAttributes_MatchExpectedRouteAndRoles()
    {
        // Arrange
        var method = typeof(RoomsController).GetMethod(nameof(RoomsController.UpdateAvailability));

        // Act
        var httpPatchAttribute = method?.GetCustomAttributes(typeof(HttpPatchAttribute), true)
            .Cast<HttpPatchAttribute>()
            .SingleOrDefault();
        var authorizeAttribute = method?.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        httpPatchAttribute.Should().NotBeNull();
        httpPatchAttribute!.Template.Should().Be("/api/Rooms/{id:guid}/availability");
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be(
            $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}");
    }

    [Test]
    public async Task Update_ValidRequest_ReturnsOkWithRoomDetailResponseDto()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var request = new UpdateRoomRequestDto { Name = "Deluxe AC Updated" };
        var responseDto = new RoomDetailResponseDto { Id = roomId, Name = "Deluxe AC Updated" };

        _roomServiceMock
            .Setup(s => s.UpdateAsync(roomId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Success(responseDto, "Room updated successfully."));

        // Act
        var result = await _controller.Update(roomId, request, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeEquivalentTo(responseDto);
    }

    [Test]
    public async Task Update_ValidationFailure_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var request = new UpdateRoomRequestDto();
        _roomServiceMock
            .Setup(s => s.UpdateAsync(roomId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Failure(
                ["Room name is required."],
                "Validation failed.",
                ServiceErrorType.Validation));

        // Act
        var result = await _controller.Update(roomId, request, CancellationToken.None);

        // Assert
        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Validation failed.");
    }

    [Test]
    public async Task Update_UnauthorizedFailure_ReturnsUnauthorizedWithErrorResponse()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var request = new UpdateRoomRequestDto();
        _roomServiceMock
            .Setup(s => s.UpdateAsync(roomId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Failure(
                "Authentication is required.",
                ServiceErrorType.Unauthorized));

        // Act
        var result = await _controller.Update(roomId, request, CancellationToken.None);

        // Assert
        var unauthorized = result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        unauthorized.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Authentication is required.");
    }

    [Test]
    public async Task Update_ForbiddenFailure_Returns403WithErrorResponse()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var request = new UpdateRoomRequestDto();
        _roomServiceMock
            .Setup(s => s.UpdateAsync(roomId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Failure(
                "Forbidden.",
                ServiceErrorType.Forbidden));

        // Act
        var result = await _controller.Update(roomId, request, CancellationToken.None);

        // Assert
        var forbidden = result.Should().BeOfType<ObjectResult>().Subject;
        forbidden.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        forbidden.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Forbidden.");
    }

    [Test]
    public async Task Update_NotFoundFailure_ReturnsNotFoundWithErrorResponse()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var request = new UpdateRoomRequestDto();
        _roomServiceMock
            .Setup(s => s.UpdateAsync(roomId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Failure(
                "Room not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.Update(roomId, request, CancellationToken.None);

        // Assert
        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Room not found.");
    }

    [Test]
    public async Task Update_ConflictFailure_ReturnsConflictWithErrorResponse()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var request = new UpdateRoomRequestDto();
        _roomServiceMock
            .Setup(s => s.UpdateAsync(roomId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Failure(
                "Duplicate room name.",
                ServiceErrorType.Conflict));

        // Act
        var result = await _controller.Update(roomId, request, CancellationToken.None);

        // Assert
        var conflict = result.Should().BeOfType<ConflictObjectResult>().Subject;
        conflict.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Duplicate room name.");
    }

    [Test]
    public async Task Update_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var request = new UpdateRoomRequestDto();
        using var cancellationTokenSource = new CancellationTokenSource();
        _roomServiceMock
            .Setup(s => s.UpdateAsync(roomId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<RoomDetailResponseDto>.Success(new RoomDetailResponseDto { Id = roomId }));

        // Act
        await _controller.Update(roomId, request, cancellationTokenSource.Token);

        // Assert
        _roomServiceMock.Verify(
            s => s.UpdateAsync(roomId, request, cancellationTokenSource.Token),
            Times.Once);
    }

    [Test]
    public void Update_HttpPutAndAuthorizeAttributes_MatchExpectedRouteAndRoles()
    {
        // Arrange
        var method = typeof(RoomsController).GetMethod(nameof(RoomsController.Update));

        // Act
        var httpPutAttribute = method?.GetCustomAttributes(typeof(HttpPutAttribute), true)
            .Cast<HttpPutAttribute>()
            .SingleOrDefault();
        var authorizeAttribute = method?.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        httpPutAttribute.Should().NotBeNull();
        httpPutAttribute!.Template.Should().Be("/api/Rooms/{id:guid}");
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be(
            $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}");
    }

    [Test]
    public async Task Delete_ValidRequest_ReturnsNoContent()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        _roomServiceMock
            .Setup(s => s.DeleteAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Success(true, "Room deleted successfully."));

        // Act
        var result = await _controller.Delete(roomId, CancellationToken.None);

        // Assert
        var noContent = result.Should().BeOfType<NoContentResult>().Subject;
        noContent.StatusCode.Should().Be(StatusCodes.Status204NoContent);
    }

    [Test]
    public async Task Delete_ValidationFailure_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        _roomServiceMock
            .Setup(s => s.DeleteAsync(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Failure(
                "Room ID is required.",
                ServiceErrorType.Validation));

        // Act
        var result = await _controller.Delete(Guid.Empty, CancellationToken.None);

        // Assert
        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Room ID is required.");
    }

    [Test]
    public async Task Delete_UnauthorizedFailure_ReturnsUnauthorizedWithErrorResponse()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        _roomServiceMock
            .Setup(s => s.DeleteAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Failure(
                "Authentication is required.",
                ServiceErrorType.Unauthorized));

        // Act
        var result = await _controller.Delete(roomId, CancellationToken.None);

        // Assert
        var unauthorized = result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        unauthorized.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Authentication is required.");
    }

    [Test]
    public async Task Delete_ForbiddenFailure_Returns403WithErrorResponse()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        _roomServiceMock
            .Setup(s => s.DeleteAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Failure(
                "Forbidden.",
                ServiceErrorType.Forbidden));

        // Act
        var result = await _controller.Delete(roomId, CancellationToken.None);

        // Assert
        var forbidden = result.Should().BeOfType<ObjectResult>().Subject;
        forbidden.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        forbidden.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Forbidden.");
    }

    [Test]
    public async Task Delete_NotFoundFailure_ReturnsNotFoundWithErrorResponse()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        _roomServiceMock
            .Setup(s => s.DeleteAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Failure(
                "Room not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.Delete(roomId, CancellationToken.None);

        // Assert
        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Room not found.");
    }

    [Test]
    public async Task Delete_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        using var cancellationTokenSource = new CancellationTokenSource();
        _roomServiceMock
            .Setup(s => s.DeleteAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Success(true));

        // Act
        await _controller.Delete(roomId, cancellationTokenSource.Token);

        // Assert
        _roomServiceMock.Verify(
            s => s.DeleteAsync(roomId, cancellationTokenSource.Token),
            Times.Once);
    }

    [Test]
    public void Delete_HttpDeleteAndAuthorizeAttributes_MatchExpectedRouteAndRoles()
    {
        // Arrange
        var method = typeof(RoomsController).GetMethod(nameof(RoomsController.Delete));

        // Act
        var httpDeleteAttribute = method?.GetCustomAttributes(typeof(HttpDeleteAttribute), true)
            .Cast<HttpDeleteAttribute>()
            .SingleOrDefault();
        var authorizeAttribute = method?.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        httpDeleteAttribute.Should().NotBeNull();
        httpDeleteAttribute!.Template.Should().Be("/api/Rooms/{id:guid}");
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be(
            $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}");
    }
}
