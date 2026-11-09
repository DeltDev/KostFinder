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
        var failureResult = ServiceResult<LoginResponseDto>.Failure("Invalid email or password.");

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
}