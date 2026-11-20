using System.Reflection;
using FluentAssertions;
using KostFinder.API.Controllers;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Users;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace KostFinder.Tests.Controllers;

[TestFixture]
public class UsersControllerTests
{
    [SetUp]
    public void SetUp()
    {
        _userServiceMock = new Mock<IUserService>();
        _controller = new UsersController(_userServiceMock.Object);
    }

    private Mock<IUserService> _userServiceMock = null!;
    private UsersController _controller = null!;

    [TestCase(nameof(UsersController.GetAll))]
    [TestCase(nameof(UsersController.GetSummary))]
    [TestCase(nameof(UsersController.Create))]
    [TestCase(nameof(UsersController.Update))]
    [TestCase(nameof(UsersController.UpdateRole))]
    [TestCase(nameof(UsersController.Delete))]
    public void UsersController_AdminOnlyAction_DecoratedWithAdminAuthorizeAttribute(string methodName)
    {
        // Act
        var method = typeof(UsersController).GetMethod(methodName);
        var authAttribute = method?.GetCustomAttribute<AuthorizeAttribute>();

        // Assert
        authAttribute.Should().NotBeNull();
        authAttribute!.Roles.Should().Be(nameof(UserRole.Admin));
    }

    [Test]
    public void GetKostOwners_DecoratedWithAuthorizeAttribute_AllowsAdminAndHumanResources()
    {
        // Act
        var method = typeof(UsersController).GetMethod(nameof(UsersController.GetKostOwners));
        var authAttribute = method?.GetCustomAttribute<AuthorizeAttribute>();

        // Assert
        authAttribute.Should().NotBeNull();
        authAttribute!.Roles.Should().Be(
            $"{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}");
    }

    [Test]
    public async Task Create_ServiceFailsWithValidationError_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateUserRequestDto
        {
            Email = "invalid-email",
            Password = "123",
            FullName = "",
            Role = UserRole.User
        };

        var serviceResult = ServiceResult<UserResponseDto>.Failure(
            "Validation failed.",
            ServiceErrorType.Validation,
            ["Email is required.", "Password too short."]);

        _userServiceMock.Setup(s => s.CreateUserAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.Value.Should().BeOfType<ErrorResponse>();
        var errorResponse = badRequestResult.Value as ErrorResponse;
        errorResponse!.Message.Should().Be("Validation failed.");
        errorResponse.Errors.Should().Contain("Email is required.");
    }

    [Test]
    public async Task Create_ServiceFailsWithConflict_ReturnsConflict()
    {
        // Arrange
        var request = new CreateUserRequestDto
        {
            Email = "existing@kostfinder.com",
            Password = "Password123",
            FullName = "Existing User",
            Role = UserRole.User
        };

        var serviceResult = ServiceResult<UserResponseDto>.Failure(
            "A user with this email already exists.",
            ServiceErrorType.Conflict);

        _userServiceMock.Setup(s => s.CreateUserAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<ConflictObjectResult>();
        var conflictResult = result as ConflictObjectResult;
        conflictResult!.Value.Should().BeOfType<ErrorResponse>();
        var errorResponse = conflictResult.Value as ErrorResponse;
        errorResponse!.Message.Should().Be("A user with this email already exists.");
    }

    [Test]
    public async Task Create_ServiceFailsWithForbidden_ReturnsForbidden()
    {
        // Arrange
        var request = new CreateUserRequestDto
        {
            Email = "test@kostfinder.com",
            Password = "Password123",
            FullName = "Test User",
            Role = UserRole.User
        };

        var serviceResult = ServiceResult<UserResponseDto>.Failure(
            "Access denied.",
            ServiceErrorType.Forbidden);

        _userServiceMock.Setup(s => s.CreateUserAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<ObjectResult>();
        var objectResult = result as ObjectResult;
        objectResult!.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        objectResult.Value.Should().BeOfType<ErrorResponse>();
    }

    [Test]
    public async Task Create_ServiceSucceeds_ReturnsCreatedWithUserResponseDto()
    {
        // Arrange
        var newUserId = Guid.NewGuid();
        var request = new CreateUserRequestDto
        {
            Email = "newuser@kostfinder.com",
            Password = "Password123",
            FullName = "New User",
            Role = UserRole.KostOwner
        };

        var responseDto = new UserResponseDto
        {
            Id = newUserId,
            Email = request.Email,
            FullName = request.FullName,
            Role = request.Role,
            CreatedAt = DateTime.UtcNow
        };

        var serviceResult = ServiceResult<UserResponseDto>.Success(responseDto, "User created successfully.");

        _userServiceMock.Setup(s => s.CreateUserAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<CreatedResult>();
        var createdResult = result as CreatedResult;
        createdResult!.Location.Should().Be($"/api/users/{newUserId}");
        createdResult.Value.Should().BeEquivalentTo(responseDto);
    }

    [Test]
    public async Task GetAll_ServiceFails_ReturnsBadRequest()
    {
        // Arrange
        var query = new UserFilterQueryDto();
        var serviceResult = ServiceResult<PagedResult<UserResponseDto>>.Failure(
            "Database error.",
            ServiceErrorType.Validation);

        _userServiceMock.Setup(s => s.GetAllUsersAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.GetAll(query, CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.Value.Should().BeOfType<ErrorResponse>();
        var errorResponse = badRequestResult.Value as ErrorResponse;
        errorResponse!.Message.Should().Be("Database error.");
    }

    [Test]
    public async Task GetAll_ServiceSucceeds_ReturnsOkWithPagedUsers()
    {
        // Arrange
        var query = new UserFilterQueryDto(Search: "admin", PageNumber: 1, PageSize: 10);
        var users = new List<UserResponseDto>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Email = "admin@kostfinder.com",
                FullName = "Admin User",
                Role = UserRole.Admin,
                CreatedAt = DateTime.UtcNow
            }
        };

        var pagedResult = new PagedResult<UserResponseDto>
        {
            Items = users,
            PageNumber = 1,
            PageSize = 10,
            TotalCount = 1
        };

        var serviceResult = ServiceResult<PagedResult<UserResponseDto>>.Success(
            pagedResult,
            "Users retrieved successfully.");

        _userServiceMock.Setup(s => s.GetAllUsersAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.GetAll(query, CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeEquivalentTo(pagedResult);
    }

    [Test]
    public async Task GetAll_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        var query = new UserFilterQueryDto();
        using var cts = new CancellationTokenSource();
        var token = cts.Token;
        var serviceResult = ServiceResult<PagedResult<UserResponseDto>>.Success(
            new PagedResult<UserResponseDto>(),
            "Users retrieved successfully.");

        _userServiceMock.Setup(s => s.GetAllUsersAsync(query, token))
            .ReturnsAsync(serviceResult);

        // Act
        await _controller.GetAll(query, token);

        // Assert
        _userServiceMock.Verify(s => s.GetAllUsersAsync(query, token), Times.Once);
    }

    [Test]
    public async Task GetKostOwners_ServiceSucceeds_ReturnsOkWithOwnerOptions()
    {
        // Arrange
        var owners = new List<KostOwnerOptionDto>
        {
            new(Guid.NewGuid(), "Budi Owner", "budi@kostfinder.com"),
            new(Guid.NewGuid(), "Siti Owner", "siti@kostfinder.com")
        };
        var serviceResult = ServiceResult<IReadOnlyList<KostOwnerOptionDto>>.Success(
            owners,
            "Kost owners retrieved successfully.");

        _userServiceMock.Setup(s => s.GetKostOwnersAsync("owner", It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.GetKostOwners("owner", CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeEquivalentTo(owners);
    }

    [Test]
    public async Task GetKostOwners_ServiceFails_ReturnsBadRequest()
    {
        // Arrange
        _userServiceMock.Setup(s => s.GetKostOwnersAsync(null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<KostOwnerOptionDto>>.Failure(
                "Failed to retrieve kost owners.",
                ServiceErrorType.Validation));

        // Act
        var result = await _controller.GetKostOwners(null, CancellationToken.None);

        // Assert
        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Failed to retrieve kost owners.");
    }

    [Test]
    public async Task GetKostOwners_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        using var cts = new CancellationTokenSource();
        var token = cts.Token;
        var serviceResult = ServiceResult<IReadOnlyList<KostOwnerOptionDto>>.Success(
            [],
            "Kost owners retrieved successfully.");

        _userServiceMock.Setup(s => s.GetKostOwnersAsync(null, token))
            .ReturnsAsync(serviceResult);

        // Act
        await _controller.GetKostOwners(null, token);

        // Assert
        _userServiceMock.Verify(s => s.GetKostOwnersAsync(null, token), Times.Once);
    }

    [Test]
    public async Task GetSummary_ServiceSucceeds_ReturnsOkWithUserSummaryDto()
    {
        // Arrange
        var summary = new UserSummaryDto(10, 5, 3, 1, 1);

        var serviceResult = ServiceResult<UserSummaryDto>.Success(
            summary,
            "User summary retrieved successfully.");

        _userServiceMock.Setup(s => s.GetUserSummaryAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.GetSummary(CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeEquivalentTo(summary);
    }

    [Test]
    public async Task GetSummary_ServiceFails_ReturnsBadRequest()
    {
        // Arrange
        var serviceResult = ServiceResult<UserSummaryDto>.Failure(
            "Database error",
            ServiceErrorType.Validation);

        _userServiceMock.Setup(s => s.GetUserSummaryAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.GetSummary(CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badRequestResult.Value.Should().BeOfType<ErrorResponse>();
    }

    [Test]
    public async Task GetSummary_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        using var cts = new CancellationTokenSource();
        var token = cts.Token;
        var serviceResult = ServiceResult<UserSummaryDto>.Success(
            new UserSummaryDto(0, 0, 0, 0, 0),
            "User summary retrieved successfully.");

        _userServiceMock.Setup(s => s.GetUserSummaryAsync(token))
            .ReturnsAsync(serviceResult);

        // Act
        await _controller.GetSummary(token);

        // Assert
        _userServiceMock.Verify(s => s.GetUserSummaryAsync(token), Times.Once);
    }

    [Test]
    public async Task Update_ValidRequest_ReturnsOkWithUpdatedUser()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRequestDto
        {
            FullName = "Updated Name",
            Email = "updated@kostfinder.com"
        };

        var expectedDto = new UserResponseDto
        {
            Id = userId,
            FullName = request.FullName,
            Email = request.Email,
            Role = UserRole.KostOwner,
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            UpdatedAt = DateTime.UtcNow
        };

        var serviceResult = ServiceResult<UserResponseDto>.Success(
            expectedDto,
            "User updated successfully.");

        _userServiceMock.Setup(s => s.UpdateUserAsync(userId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.Update(userId, request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeEquivalentTo(expectedDto);
    }

    [Test]
    public async Task Update_ServiceReturnsNotFound_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRequestDto
        {
            FullName = "Updated Name",
            Email = "updated@kostfinder.com"
        };

        var serviceResult = ServiceResult<UserResponseDto>.Failure(
            $"User with ID '{userId}' was not found.",
            ServiceErrorType.NotFound);

        _userServiceMock.Setup(s => s.UpdateUserAsync(userId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.Update(userId, request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
        var notFoundResult = result as NotFoundObjectResult;
        notFoundResult!.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        var errorResponse = notFoundResult.Value as ErrorResponse;
        errorResponse!.Message.Should().Be($"User with ID '{userId}' was not found.");
    }

    [Test]
    public async Task Update_ServiceReturnsConflict_ReturnsConflict()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRequestDto
        {
            FullName = "Updated Name",
            Email = "existing@kostfinder.com"
        };

        var serviceResult = ServiceResult<UserResponseDto>.Failure(
            "A user with this email already exists.",
            ServiceErrorType.Conflict);

        _userServiceMock.Setup(s => s.UpdateUserAsync(userId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.Update(userId, request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<ConflictObjectResult>();
        var conflictResult = result as ConflictObjectResult;
        conflictResult!.StatusCode.Should().Be(StatusCodes.Status409Conflict);
        var errorResponse = conflictResult.Value as ErrorResponse;
        errorResponse!.Message.Should().Be("A user with this email already exists.");
    }

    [Test]
    public async Task Update_ServiceReturnsValidationError_ReturnsBadRequest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRequestDto
        {
            FullName = "",
            Email = "invalid"
        };

        var serviceResult = ServiceResult<UserResponseDto>.Failure(
            "Validation failed.",
            ServiceErrorType.Validation,
            ["Full name is required."]);

        _userServiceMock.Setup(s => s.UpdateUserAsync(userId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.Update(userId, request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        var errorResponse = badRequestResult.Value as ErrorResponse;
        errorResponse!.Message.Should().Be("Validation failed.");
    }

    [Test]
    public async Task Update_ServiceReturnsForbidden_ReturnsForbidden()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRequestDto
        {
            FullName = "Admin Name",
            Email = "admin@kostfinder.com"
        };

        var serviceResult = ServiceResult<UserResponseDto>.Failure(
            "Forbidden.",
            ServiceErrorType.Forbidden);

        _userServiceMock.Setup(s => s.UpdateUserAsync(userId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.Update(userId, request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<ObjectResult>();
        var objectResult = result as ObjectResult;
        objectResult!.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        var errorResponse = objectResult.Value as ErrorResponse;
        errorResponse!.Message.Should().Be("Forbidden.");
    }

    [Test]
    public async Task Update_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRequestDto
        {
            FullName = "Updated Name",
            Email = "updated@kostfinder.com"
        };
        using var cts = new CancellationTokenSource();
        var token = cts.Token;

        var serviceResult = ServiceResult<UserResponseDto>.Success(
            new UserResponseDto { Id = userId },
            "User updated successfully.");

        _userServiceMock.Setup(s => s.UpdateUserAsync(userId, request, token))
            .ReturnsAsync(serviceResult);

        // Act
        await _controller.Update(userId, request, token);

        // Assert
        _userServiceMock.Verify(s => s.UpdateUserAsync(userId, request, token), Times.Once);
    }

    [Test]
    public async Task UpdateRole_ValidRequest_ReturnsOkWithUpdatedUser()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRoleRequestDto(UserRole.KostOwner);

        var expectedDto = new UserResponseDto(
            userId,
            "user@kostfinder.com",
            "User Name",
            UserRole.KostOwner,
            DateTime.UtcNow.AddDays(-1),
            DateTime.UtcNow
        );

        var serviceResult = ServiceResult<UserResponseDto>.Success(
            expectedDto,
            "User role updated successfully.");

        _userServiceMock.Setup(s => s.UpdateUserRoleAsync(userId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.UpdateRole(userId, request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeEquivalentTo(expectedDto);
    }

    [Test]
    public async Task UpdateRole_ServiceReturnsNotFound_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRoleRequestDto(UserRole.User);

        var serviceResult = ServiceResult<UserResponseDto>.Failure(
            $"User with ID '{userId}' was not found.",
            ServiceErrorType.NotFound);

        _userServiceMock.Setup(s => s.UpdateUserRoleAsync(userId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.UpdateRole(userId, request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
        var notFoundResult = result as NotFoundObjectResult;
        notFoundResult!.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        var errorResponse = notFoundResult.Value as ErrorResponse;
        errorResponse!.Message.Should().Be($"User with ID '{userId}' was not found.");
    }

    [Test]
    public async Task UpdateRole_ServiceReturnsValidationError_ReturnsBadRequest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRoleRequestDto((UserRole)999);

        var serviceResult = ServiceResult<UserResponseDto>.Failure(
            "Validation failed.",
            ServiceErrorType.Validation,
            ["A valid user role must be selected."]);

        _userServiceMock.Setup(s => s.UpdateUserRoleAsync(userId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.UpdateRole(userId, request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        var errorResponse = badRequestResult.Value as ErrorResponse;
        errorResponse!.Message.Should().Be("Validation failed.");
    }

    [Test]
    public async Task UpdateRole_ServiceReturnsForbidden_ReturnsForbidden()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRoleRequestDto(UserRole.User);

        var serviceResult = ServiceResult<UserResponseDto>.Failure(
            "Administrator cannot demote their own account from the Admin role.",
            ServiceErrorType.Forbidden);

        _userServiceMock.Setup(s => s.UpdateUserRoleAsync(userId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.UpdateRole(userId, request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<ObjectResult>();
        var objectResult = result as ObjectResult;
        objectResult!.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        var errorResponse = objectResult.Value as ErrorResponse;
        errorResponse!.Message.Should().Be("Administrator cannot demote their own account from the Admin role.");
    }

    [Test]
    public async Task UpdateRole_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRoleRequestDto(UserRole.HumanResources);
        using var cts = new CancellationTokenSource();
        var token = cts.Token;

        var serviceResult = ServiceResult<UserResponseDto>.Success(
            new UserResponseDto { Id = userId },
            "User role updated successfully.");

        _userServiceMock.Setup(s => s.UpdateUserRoleAsync(userId, request, token))
            .ReturnsAsync(serviceResult);

        // Act
        await _controller.UpdateRole(userId, request, token);

        // Assert
        _userServiceMock.Verify(s => s.UpdateUserRoleAsync(userId, request, token), Times.Once);
    }

    [Test]
    public async Task Delete_ServiceSucceeds_ReturnsNoContent()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _userServiceMock.Setup(s => s.DeleteUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Success(true, "User deleted successfully."));

        // Act
        var result = await _controller.Delete(userId, CancellationToken.None);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }

    [Test]
    public async Task Delete_ServiceFailsWithNotFound_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _userServiceMock.Setup(s => s.DeleteUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Failure($"User '{userId}' was not found.", ServiceErrorType.NotFound));

        // Act
        var result = await _controller.Delete(userId, CancellationToken.None);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
        var notFoundResult = result as NotFoundObjectResult;
        notFoundResult!.Value.Should().BeOfType<ErrorResponse>();
    }

    [Test]
    public async Task Delete_ServiceFailsWithValidationError_ReturnsBadRequest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _userServiceMock.Setup(s => s.DeleteUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Failure("You cannot delete your own account.", ServiceErrorType.Validation));

        // Act
        var result = await _controller.Delete(userId, CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.Value.Should().BeOfType<ErrorResponse>();
    }

    [Test]
    public async Task Delete_ServiceFailsWithUnauthorized_ReturnsUnauthorized()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _userServiceMock.Setup(s => s.DeleteUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Failure("Authentication is required.", ServiceErrorType.Unauthorized));

        // Act
        var result = await _controller.Delete(userId, CancellationToken.None);

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Test]
    public async Task Delete_ServiceFailsWithForbidden_ReturnsForbidden()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _userServiceMock.Setup(s => s.DeleteUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Failure("Forbidden.", ServiceErrorType.Forbidden));

        // Act
        var result = await _controller.Delete(userId, CancellationToken.None);

        // Assert
        result.Should().BeOfType<ObjectResult>();
        (result as ObjectResult)!.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
    }

    [Test]
    public async Task Delete_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        var userId = Guid.NewGuid();
        using var cts = new CancellationTokenSource();
        var token = cts.Token;
        _userServiceMock.Setup(s => s.DeleteUserAsync(userId, token))
            .ReturnsAsync(ServiceResult<bool>.Success(true, "User deleted successfully."));

        // Act
        await _controller.Delete(userId, token);

        // Assert
        _userServiceMock.Verify(s => s.DeleteUserAsync(userId, token), Times.Once);
    }
}