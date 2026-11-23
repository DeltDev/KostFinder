using System.Security.Claims;
using FluentAssertions;
using KostFinder.API.Controllers;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.Configurations;
using KostFinder.Application.DTOs.Auth;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Moq;

namespace KostFinder.Tests.Controllers;

[TestFixture]
public class AuthControllerTests
{
    private const string RefreshTokenCookieName = "test_refresh_token";

    [SetUp]
    public void SetUp()
    {
        _authServiceMock = new Mock<IAuthService>();
        _controller = new AuthController(
            _authServiceMock.Object,
            Options.Create(new AuthCookieOptions
            {
                Name = RefreshTokenCookieName,
                Path = "/api/Auth",
                SameSite = "Lax",
                Secure = false
            })
        )
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }

    private Mock<IAuthService> _authServiceMock = null!;
    private AuthController _controller = null!;

    [Test]
    public async Task Login_ValidAdminCredentials_ReturnsOkWithLoginResponseDto()
    {
        // Arrange
        var request = new LoginRequestDto("admin@kostfinder.com", "Admin@123456");
        var loginData = new LoginResultDto(
            "jwt-mock-token",
            "refresh-mock-token",
            DateTime.UtcNow.AddDays(7),
            3600,
            new AuthUserDto(
                Guid.NewGuid(),
                request.Email,
                "System Admin",
                new List<string> { nameof(UserRole.Admin) }
            )
        );
        var serviceResult = ServiceResult<LoginResultDto>.Success(loginData, "Login successful.");

        _authServiceMock.Setup(s => s.LoginAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.Login(request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(new LoginResponseDto(
            loginData.AccessToken,
            loginData.ExpiresIn,
            loginData.User
        ));

        var setCookie = _controller.Response.Headers.SetCookie.ToString();
        setCookie.Should().Contain($"{RefreshTokenCookieName}=refresh-mock-token");
        setCookie.Should().Contain("httponly");
    }

    [Test]
    public async Task Login_InvalidCredentials_ReturnsUnauthorized()
    {
        // Arrange
        var request = new LoginRequestDto("admin@kostfinder.com", "WrongPassword");
        var failureResult = ServiceResult<LoginResultDto>.Failure("Invalid email or password.", ServiceErrorType.Unauthorized);

        _authServiceMock.Setup(s => s.LoginAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.Login(request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
        var unauthorizedResult = result as UnauthorizedObjectResult;
        unauthorizedResult!.Value.Should().BeOfType<ErrorResponse>();
        var error = unauthorizedResult.Value as ErrorResponse;
        error!.Message.Should().Be("Invalid email or password.");
    }

    [Test]
    public async Task RefreshToken_ValidCookie_ReturnsOkWithRefreshTokenResponseDto()
    {
        // Arrange
        _controller.Request.Headers.Cookie = $"{RefreshTokenCookieName}=valid-refresh-token";

        var refreshData = new RefreshTokenResultDto(
            "new-access-token",
            "new-refresh-token",
            DateTime.UtcNow.AddDays(7),
            3600
        );
        var serviceResult = ServiceResult<RefreshTokenResultDto>.Success(refreshData, "Token refreshed successfully.");

        _authServiceMock.Setup(s => s.RefreshTokenAsync("valid-refresh-token", It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.RefreshToken(CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(new RefreshTokenResponseDto(
            refreshData.AccessToken,
            refreshData.ExpiresIn
        ));

        var setCookie = _controller.Response.Headers.SetCookie.ToString();
        setCookie.Should().Contain($"{RefreshTokenCookieName}=new-refresh-token");
        setCookie.Should().Contain("httponly");
    }

    [Test]
    public async Task RefreshToken_InvalidCookie_ReturnsBadRequestAndClearsCookie()
    {
        // Arrange
        _controller.Request.Headers.Cookie = $"{RefreshTokenCookieName}=invalid-refresh-token";

        var failureResult = ServiceResult<RefreshTokenResultDto>.Failure(
            "Invalid or expired refresh token.",
            ServiceErrorType.Validation
        );

        _authServiceMock.Setup(s => s.RefreshTokenAsync("invalid-refresh-token", It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.RefreshToken(CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.Value.Should().BeOfType<ErrorResponse>();
        var error = badRequestResult.Value as ErrorResponse;
        error!.Message.Should().Be("Invalid or expired refresh token.");

        var setCookie = _controller.Response.Headers.SetCookie.ToString();
        setCookie.Should().Contain($"{RefreshTokenCookieName}=;");
    }

    [Test]
    public async Task RefreshToken_MissingCookie_ReturnsBadRequest()
    {
        // Arrange
        var failureResult = ServiceResult<RefreshTokenResultDto>.Failure(
            "Refresh token is required.",
            ServiceErrorType.Validation
        );

        _authServiceMock.Setup(s => s.RefreshTokenAsync(string.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.RefreshToken(CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        _authServiceMock.Verify(
            s => s.RefreshTokenAsync(string.Empty, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Test]
    public async Task RevokeToken_ValidCookie_ReturnsOkAndClearsCookie()
    {
        // Arrange
        _controller.Request.Headers.Cookie = $"{RefreshTokenCookieName}=valid-refresh-token";
        var serviceResult = ServiceResult<bool>.Success(true, "Token revoked successfully.");

        _authServiceMock.Setup(s => s.RevokeTokenAsync("valid-refresh-token", It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.RevokeToken(CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();

        var setCookie = _controller.Response.Headers.SetCookie.ToString();
        setCookie.Should().Contain($"{RefreshTokenCookieName}=;");
    }

    [Test]
    public async Task RevokeToken_InvalidCookie_ReturnsBadRequestAndClearsCookie()
    {
        // Arrange
        _controller.Request.Headers.Cookie = $"{RefreshTokenCookieName}=nonexistent-token";
        var failureResult = ServiceResult<bool>.Failure("Refresh token not found.", ServiceErrorType.Validation);

        _authServiceMock.Setup(s => s.RevokeTokenAsync("nonexistent-token", It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.RevokeToken(CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.Value.Should().BeOfType<ErrorResponse>();
        var error = badRequestResult.Value as ErrorResponse;
        error!.Message.Should().Be("Refresh token not found.");

        var setCookie = _controller.Response.Headers.SetCookie.ToString();
        setCookie.Should().Contain($"{RefreshTokenCookieName}=;");
    }

    [Test]
    public async Task UpdateCurrentUser_ValidRequest_ReturnsOkWithAuthUserDto()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateProfileRequestDto("Budi Santoso");
        var authUser = new AuthUserDto(
            userId,
            "budi@example.com",
            "Budi Santoso",
            new List<string> { nameof(UserRole.User) }
        );
        var serviceResult = ServiceResult<AuthUserDto>.Success(authUser, "Profile updated successfully.");

        SetAuthenticatedUser(userId);
        _authServiceMock.Setup(s => s.UpdateProfileAsync(userId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResult);

        // Act
        var result = await _controller.UpdateCurrentUser(request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(authUser);
    }

    [Test]
    public async Task UpdateCurrentUser_MissingUserIdentifierClaim_ReturnsUnauthorized()
    {
        // Arrange
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };

        // Act
        var result = await _controller.UpdateCurrentUser(
            new UpdateProfileRequestDto("Budi Santoso"),
            CancellationToken.None
        );

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
        _authServiceMock.Verify(
            s => s.UpdateProfileAsync(
                It.IsAny<Guid>(),
                It.IsAny<UpdateProfileRequestDto>(),
                It.IsAny<CancellationToken>()
            ),
            Times.Never
        );
    }

    [Test]
    public async Task UpdateCurrentUser_UserNotFound_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var failureResult = ServiceResult<AuthUserDto>.Failure("User not found.", ServiceErrorType.NotFound);

        SetAuthenticatedUser(userId);
        _authServiceMock.Setup(s => s.UpdateProfileAsync(userId, It.IsAny<UpdateProfileRequestDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.UpdateCurrentUser(
            new UpdateProfileRequestDto("Budi Santoso"),
            CancellationToken.None
        );

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
        var notFoundResult = result as NotFoundObjectResult;
        var error = notFoundResult!.Value as ErrorResponse;
        error!.Message.Should().Be("User not found.");
    }

    [Test]
    public async Task UpdateCurrentUser_ValidationFailure_ReturnsBadRequest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var failureResult = ServiceResult<AuthUserDto>.Failure(
            "Validation failed.",
            ServiceErrorType.Validation,
            ["Full name is required."]
        );

        SetAuthenticatedUser(userId);
        _authServiceMock.Setup(s => s.UpdateProfileAsync(userId, It.IsAny<UpdateProfileRequestDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.UpdateCurrentUser(
            new UpdateProfileRequestDto(),
            CancellationToken.None
        );

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        var error = badRequestResult!.Value as ErrorResponse;
        error!.Errors.Should().Contain("Full name is required.");
    }

    [Test]
    public async Task UpdateCurrentUser_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        var userId = Guid.NewGuid();
        using var cts = new CancellationTokenSource();
        var token = cts.Token;
        var request = new UpdateProfileRequestDto("Budi Santoso");
        var authUser = new AuthUserDto(
            userId,
            "budi@example.com",
            "Budi Santoso",
            new List<string>()
        );

        SetAuthenticatedUser(userId);
        _authServiceMock.Setup(s => s.UpdateProfileAsync(userId, request, token))
            .ReturnsAsync(ServiceResult<AuthUserDto>.Success(authUser));

        // Act
        await _controller.UpdateCurrentUser(request, token);

        // Assert
        _authServiceMock.Verify(s => s.UpdateProfileAsync(userId, request, token), Times.Once);
    }

    [Test]
    public async Task ChangeCurrentUserPassword_ValidRequest_ReturnsOk()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new ChangePasswordRequestDto("current-password", "new-password");

        SetAuthenticatedUser(userId);
        _authServiceMock.Setup(s => s.ChangePasswordAsync(userId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Success(true, "Password changed successfully."));

        // Act
        var result = await _controller.ChangeCurrentUserPassword(request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Test]
    public async Task ChangeCurrentUserPassword_MissingUserIdentifierClaim_ReturnsUnauthorized()
    {
        // Arrange
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };

        // Act
        var result = await _controller.ChangeCurrentUserPassword(
            new ChangePasswordRequestDto("current-password", "new-password"),
            CancellationToken.None
        );

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
        _authServiceMock.Verify(
            s => s.ChangePasswordAsync(
                It.IsAny<Guid>(),
                It.IsAny<ChangePasswordRequestDto>(),
                It.IsAny<CancellationToken>()
            ),
            Times.Never
        );
    }

    [Test]
    public async Task ChangeCurrentUserPassword_UserNotFound_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var failureResult = ServiceResult<bool>.Failure("User not found.", ServiceErrorType.NotFound);

        SetAuthenticatedUser(userId);
        _authServiceMock.Setup(
                s => s.ChangePasswordAsync(userId, It.IsAny<ChangePasswordRequestDto>(), It.IsAny<CancellationToken>())
            )
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.ChangeCurrentUserPassword(
            new ChangePasswordRequestDto("current-password", "new-password"),
            CancellationToken.None
        );

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
        var notFoundResult = result as NotFoundObjectResult;
        var error = notFoundResult!.Value as ErrorResponse;
        error!.Message.Should().Be("User not found.");
    }

    [Test]
    public async Task ChangeCurrentUserPassword_ValidationFailure_ReturnsBadRequest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var failureResult = ServiceResult<bool>.Failure(
            "Failed to change password.",
            ServiceErrorType.Validation,
            ["Incorrect password."]
        );

        SetAuthenticatedUser(userId);
        _authServiceMock.Setup(
                s => s.ChangePasswordAsync(userId, It.IsAny<ChangePasswordRequestDto>(), It.IsAny<CancellationToken>())
            )
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.ChangeCurrentUserPassword(
            new ChangePasswordRequestDto("wrong-password", "new-password"),
            CancellationToken.None
        );

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        var error = badRequestResult!.Value as ErrorResponse;
        error!.Errors.Should().Contain("Incorrect password.");
    }

    [Test]
    public async Task ChangeCurrentUserPassword_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        var userId = Guid.NewGuid();
        using var cts = new CancellationTokenSource();
        var token = cts.Token;
        var request = new ChangePasswordRequestDto("current-password", "new-password");

        SetAuthenticatedUser(userId);
        _authServiceMock.Setup(s => s.ChangePasswordAsync(userId, request, token))
            .ReturnsAsync(ServiceResult<bool>.Success(true, "Password changed successfully."));

        // Act
        await _controller.ChangeCurrentUserPassword(request, token);

        // Assert
        _authServiceMock.Verify(s => s.ChangePasswordAsync(userId, request, token), Times.Once);
    }

    private void SetAuthenticatedUser(Guid userId)
    {
        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, userId.ToString())],
            "TestAuthentication"
        );

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
    }
}