using FluentAssertions;
using KostFinder.API.Controllers;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Auth;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace KostFinder.Tests.Controllers;

[TestFixture]
public class AuthControllerTests
{
    [SetUp]
    public void SetUp()
    {
        _authServiceMock = new Mock<IAuthService>();
        _controller = new AuthController(_authServiceMock.Object);
    }

    private Mock<IAuthService> _authServiceMock = null!;
    private AuthController _controller = null!;

    [Test]
    public async Task Login_ValidAdminCredentials_ReturnsOkWithLoginResponseDto()
    {
        // Arrange
        var request = new LoginRequestDto
        {
            Email = "admin@kostfinder.com",
            Password = "Admin@123456"
        };
        var loginData = new LoginResponseDto
        {
            AccessToken = "jwt-mock-token",
            RefreshToken = "refresh-mock-token",
            ExpiresIn = 3600,
            User = new AuthUserDto
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                FullName = "System Admin",
                Roles = new List<string> { nameof(UserRole.Admin) }
            }
        };
        var serviceResult = ServiceResult<LoginResponseDto>.Success(loginData, "Login successful.");

        _authServiceMock.Setup(s => s.LoginAsync(request))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.Login(request);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(loginData);
    }

    [Test]
    public async Task Login_InvalidCredentials_ReturnsUnauthorized()
    {
        // Arrange
        var request = new LoginRequestDto
        {
            Email = "admin@kostfinder.com",
            Password = "WrongPassword"
        };
        var failureResult = ServiceResult<LoginResponseDto>.Failure("Invalid email or password.", ServiceErrorType.Unauthorized);

        _authServiceMock.Setup(s => s.LoginAsync(request))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.Login(request);

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
        var unauthorizedResult = result as UnauthorizedObjectResult;
        unauthorizedResult!.Value.Should().BeOfType<ErrorResponse>();
        var error = unauthorizedResult.Value as ErrorResponse;
        error!.Message.Should().Be("Invalid email or password.");
    }

    [Test]
    public async Task RefreshToken_ValidToken_ReturnsOkWithRefreshTokenResponseDto()
    {
        // Arrange
        var request = new RefreshTokenRequestDto
        {
            RefreshToken = "valid-refresh-token"
        };
        var refreshData = new RefreshTokenResponseDto
        {
            AccessToken = "new-access-token",
            RefreshToken = "new-refresh-token",
            ExpiresIn = 3600
        };
        var serviceResult = ServiceResult<RefreshTokenResponseDto>.Success(refreshData, "Token refreshed successfully.");

        _authServiceMock.Setup(s => s.RefreshTokenAsync(request))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.RefreshToken(request);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(refreshData);
    }

    [Test]
    public async Task RefreshToken_InvalidToken_ReturnsBadRequest()
    {
        // Arrange
        var request = new RefreshTokenRequestDto
        {
            RefreshToken = "invalid-refresh-token"
        };
        var failureResult = ServiceResult<RefreshTokenResponseDto>.Failure("Invalid or expired refresh token.", ServiceErrorType.Validation);

        _authServiceMock.Setup(s => s.RefreshTokenAsync(request))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.RefreshToken(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.Value.Should().BeOfType<ErrorResponse>();
        var error = badRequestResult.Value as ErrorResponse;
        error!.Message.Should().Be("Invalid or expired refresh token.");
    }

    [Test]
    public async Task RevokeToken_ValidToken_ReturnsOk()
    {
        // Arrange
        var request = new RevokeTokenRequestDto
        {
            RefreshToken = "valid-refresh-token"
        };
        var serviceResult = ServiceResult<bool>.Success(true, "Token revoked successfully.");

        _authServiceMock.Setup(s => s.RevokeTokenAsync(request))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.RevokeToken(request);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Test]
    public async Task RevokeToken_InvalidToken_ReturnsBadRequest()
    {
        // Arrange
        var request = new RevokeTokenRequestDto
        {
            RefreshToken = "nonexistent-token"
        };
        var failureResult = ServiceResult<bool>.Failure("Refresh token not found.", ServiceErrorType.Validation);

        _authServiceMock.Setup(s => s.RevokeTokenAsync(request))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.RevokeToken(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.Value.Should().BeOfType<ErrorResponse>();
        var error = badRequestResult.Value as ErrorResponse;
        error!.Message.Should().Be("Refresh token not found.");
    }
}