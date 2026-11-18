using FluentAssertions;
using KostFinder.Application.Common.Result;
using KostFinder.Application.Configurations;
using KostFinder.Application.DTOs.Auth;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Application.Validators.Auth;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Models;
using KostFinder.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;

namespace KostFinder.Tests.Infrastructure.Services;

[TestFixture]
public class AuthServiceTests
{
    private Mock<UserManager<ApplicationUser>> _userManagerMock = null!;
    private Mock<IJwtTokenService> _jwtTokenServiceMock = null!;
    private Mock<IRefreshTokenRepository> _refreshTokenRepositoryMock = null!;
    private IOptions<JwtOptions> _jwtOptions = null!;
    private AuthService _authService = null!;

    [SetUp]
    public void SetUp()
    {
        var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
        _userManagerMock = new Mock<UserManager<ApplicationUser>>(
            userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!
        );

        _jwtTokenServiceMock = new Mock<IJwtTokenService>();
        _refreshTokenRepositoryMock = new Mock<IRefreshTokenRepository>();

        _jwtOptions = Options.Create(new JwtOptions
        {
            SecretKey = "super-secret-key-for-testing-purposes-only!",
            Issuer = "KostFinderTest",
            Audience = "KostFinderTestClient",
            ExpiryInMinutes = 60,
            RefreshTokenExpiryInDays = 7
        });

        _authService = new AuthService(
            _userManagerMock.Object,
            _jwtTokenServiceMock.Object,
            _jwtOptions,
            _refreshTokenRepositoryMock.Object,
            new UpdateProfileRequestDtoValidator(),
            new ChangePasswordRequestDtoValidator()
        );
    }

    [Test]
    public async Task LoginAsync_ValidCredentials_ReturnsLoginResponseWithAccessTokenAndRefreshToken()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ApplicationUser
        {
            Id = userId,
            Email = "admin@kostfinder.com",
            FullName = "Admin User"
        };
        var request = new LoginRequestDto
        {
            Email = "admin@kostfinder.com",
            Password = "Password123!"
        };

        _userManagerMock.Setup(m => m.FindByEmailAsync(request.Email))
            .ReturnsAsync(user);
        _userManagerMock.Setup(m => m.CheckPasswordAsync(user, request.Password))
            .ReturnsAsync(true);
        _userManagerMock.Setup(m => m.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { nameof(UserRole.Admin) });

        _jwtTokenServiceMock.Setup(m => m.GenerateToken(userId, user.Email, user.FullName, It.IsAny<IEnumerable<string>>()))
            .Returns("access-token-123");
        _jwtTokenServiceMock.Setup(m => m.GenerateRefreshToken())
            .Returns("refresh-token-123");

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.AccessToken.Should().Be("access-token-123");
        result.Data.RefreshToken.Should().Be("refresh-token-123");
        result.Data.ExpiresIn.Should().Be(3600);
        result.Data.User.Id.Should().Be(userId);

        _refreshTokenRepositoryMock.Verify(
            r => r.AddAsync(It.Is<RefreshToken>(rt => rt.Token == "refresh-token-123" && rt.UserId == userId), It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Test]
    public async Task LoginAsync_UserNotFound_ReturnsFailure()
    {
        // Arrange
        var request = new LoginRequestDto
        {
            Email = "unknown@kostfinder.com",
            Password = "Password123!"
        };

        _userManagerMock.Setup(m => m.FindByEmailAsync(request.Email))
            .ReturnsAsync((ApplicationUser?)null);

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Invalid email or password.");
        _refreshTokenRepositoryMock.Verify(r => r.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task LoginAsync_InvalidPassword_ReturnsFailure()
    {
        // Arrange
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "admin@kostfinder.com",
            FullName = "Admin User"
        };
        var request = new LoginRequestDto
        {
            Email = "admin@kostfinder.com",
            Password = "WrongPassword"
        };

        _userManagerMock.Setup(m => m.FindByEmailAsync(request.Email))
            .ReturnsAsync(user);
        _userManagerMock.Setup(m => m.CheckPasswordAsync(user, request.Password))
            .ReturnsAsync(false);

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Invalid email or password.");
        _refreshTokenRepositoryMock.Verify(r => r.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task RefreshTokenAsync_ValidActiveToken_RotatesTokenAndReturnsNewTokens()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ApplicationUser
        {
            Id = userId,
            Email = "admin@kostfinder.com",
            FullName = "Admin User"
        };
        var initialRefreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Token = "old-refresh-token",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        };

        _refreshTokenRepositoryMock.Setup(r => r.GetByTokenAsync("old-refresh-token", It.IsAny<CancellationToken>()))
            .ReturnsAsync(initialRefreshToken);

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync(user);
        _userManagerMock.Setup(m => m.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { nameof(UserRole.Admin) });

        _jwtTokenServiceMock.Setup(m => m.GenerateRefreshToken())
            .Returns("new-refresh-token");
        _jwtTokenServiceMock.Setup(m => m.GenerateToken(userId, user.Email, user.FullName, It.IsAny<IEnumerable<string>>()))
            .Returns("new-access-token");

        var request = new RefreshTokenRequestDto
        {
            RefreshToken = "old-refresh-token"
        };

        // Act
        var result = await _authService.RefreshTokenAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.AccessToken.Should().Be("new-access-token");
        result.Data.RefreshToken.Should().Be("new-refresh-token");

        // Existing token must be updated with new token string and fresh expiration
        _refreshTokenRepositoryMock.Verify(
            r => r.UpdateAsync(It.Is<RefreshToken>(rt => rt.Token == "new-refresh-token" && rt.UserId == userId), It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Test]
    public async Task RefreshTokenAsync_EmptyToken_ReturnsFailure()
    {
        // Arrange
        var request = new RefreshTokenRequestDto { RefreshToken = "" };

        // Act
        var result = await _authService.RefreshTokenAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Refresh token is required.");
        _refreshTokenRepositoryMock.Verify(r => r.GetByTokenAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task RefreshTokenAsync_TokenDoesNotExist_ReturnsFailure()
    {
        // Arrange
        var request = new RefreshTokenRequestDto { RefreshToken = "nonexistent-token" };
        _refreshTokenRepositoryMock.Setup(r => r.GetByTokenAsync("nonexistent-token", It.IsAny<CancellationToken>()))
            .ReturnsAsync((RefreshToken?)null);

        // Act
        var result = await _authService.RefreshTokenAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Invalid or expired refresh token.");
    }

    [Test]
    public async Task RefreshTokenAsync_ExpiredToken_ReturnsFailure()
    {
        // Arrange
        var expiredToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Token = "expired-token",
            ExpiresAt = DateTime.UtcNow.AddMinutes(-10),
            CreatedAt = DateTime.UtcNow.AddDays(-7)
        };
        _refreshTokenRepositoryMock.Setup(r => r.GetByTokenAsync("expired-token", It.IsAny<CancellationToken>()))
            .ReturnsAsync(expiredToken);

        var request = new RefreshTokenRequestDto { RefreshToken = "expired-token" };

        // Act
        var result = await _authService.RefreshTokenAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Invalid or expired refresh token.");
        _refreshTokenRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task RefreshTokenAsync_RevokedToken_ReturnsFailure()
    {
        // Arrange
        var revokedToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Token = "revoked-token",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow,
            RevokedAt = DateTime.UtcNow.AddMinutes(-5)
        };
        _refreshTokenRepositoryMock.Setup(r => r.GetByTokenAsync("revoked-token", It.IsAny<CancellationToken>()))
            .ReturnsAsync(revokedToken);

        var request = new RefreshTokenRequestDto { RefreshToken = "revoked-token" };

        // Act
        var result = await _authService.RefreshTokenAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Invalid or expired refresh token.");
        _refreshTokenRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task RevokeTokenAsync_ValidActiveToken_RevokesTokenSuccessfully()
    {
        // Arrange
        var token = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Token = "token-to-revoke",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        };
        _refreshTokenRepositoryMock.Setup(r => r.GetByTokenAsync("token-to-revoke", It.IsAny<CancellationToken>()))
            .ReturnsAsync(token);

        var request = new RevokeTokenRequestDto { RefreshToken = "token-to-revoke" };

        // Act
        var result = await _authService.RevokeTokenAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("Token revoked successfully.");

        _refreshTokenRepositoryMock.Verify(
            r => r.UpdateAsync(It.Is<RefreshToken>(rt => rt.Token == "token-to-revoke" && rt.IsRevoked), It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Test]
    public async Task RevokeTokenAsync_TokenDoesNotExist_ReturnsFailure()
    {
        // Arrange
        var request = new RevokeTokenRequestDto { RefreshToken = "nonexistent-token" };
        _refreshTokenRepositoryMock.Setup(r => r.GetByTokenAsync("nonexistent-token", It.IsAny<CancellationToken>()))
            .ReturnsAsync((RefreshToken?)null);

        // Act
        var result = await _authService.RevokeTokenAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Refresh token not found.");
        _refreshTokenRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task RevokeTokenAsync_AlreadyRevokedToken_ReturnsFailure()
    {
        // Arrange
        var token = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Token = "already-revoked-token",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow,
            RevokedAt = DateTime.UtcNow.AddHours(-1)
        };
        _refreshTokenRepositoryMock.Setup(r => r.GetByTokenAsync("already-revoked-token", It.IsAny<CancellationToken>()))
            .ReturnsAsync(token);

        var request = new RevokeTokenRequestDto { RefreshToken = "already-revoked-token" };

        // Act
        var result = await _authService.RevokeTokenAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Refresh token is already revoked.");
        _refreshTokenRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task GetCurrentUserAsync_ValidUserId_ReturnsAuthUserDto()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ApplicationUser
        {
            Id = userId,
            Email = "admin@kostfinder.com",
            FullName = "Admin User"
        };

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync(user);
        _userManagerMock.Setup(m => m.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { nameof(UserRole.Admin) });

        // Act
        var result = await _authService.GetCurrentUserAsync(userId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Id.Should().Be(userId);
        result.Data.Email.Should().Be("admin@kostfinder.com");
        result.Data.FullName.Should().Be("Admin User");
        result.Data.Roles.Should().Contain(nameof(UserRole.Admin));
    }

    [Test]
    public async Task GetCurrentUserAsync_UserNotFound_ReturnsFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync((ApplicationUser?)null);

        // Act
        var result = await _authService.GetCurrentUserAsync(userId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("User not found.");
    }

    [Test]
    public async Task LoginAsync_UserIsSoftDeleted_ReturnsFailure()
    {
        // Arrange
        var deletedUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "deleted@kostfinder.com",
            FullName = "Deleted User",
            IsDeleted = true,
            DeletedAt = DateTime.UtcNow
        };
        var request = new LoginRequestDto
        {
            Email = "deleted@kostfinder.com",
            Password = "Password123!"
        };

        _userManagerMock.Setup(m => m.FindByEmailAsync(request.Email))
            .ReturnsAsync(deletedUser);

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Invalid email or password.");
        _refreshTokenRepositoryMock.Verify(r => r.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task RefreshTokenAsync_UserIsSoftDeleted_ReturnsFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var token = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Token = "valid-refresh-token",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        };
        var deletedUser = new ApplicationUser
        {
            Id = userId,
            Email = "deleted@kostfinder.com",
            FullName = "Deleted User",
            IsDeleted = true,
            DeletedAt = DateTime.UtcNow
        };

        _refreshTokenRepositoryMock.Setup(r => r.GetByTokenAsync("valid-refresh-token", It.IsAny<CancellationToken>()))
            .ReturnsAsync(token);
        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync(deletedUser);

        // Act
        var result = await _authService.RefreshTokenAsync(new RefreshTokenRequestDto { RefreshToken = "valid-refresh-token" });

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("User not found.");
    }

    [Test]
    public async Task GetCurrentUserAsync_UserIsSoftDeleted_ReturnsFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var deletedUser = new ApplicationUser
        {
            Id = userId,
            Email = "deleted@kostfinder.com",
            FullName = "Deleted User",
            IsDeleted = true,
            DeletedAt = DateTime.UtcNow
        };

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync(deletedUser);

        // Act
        var result = await _authService.GetCurrentUserAsync(userId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("User not found.");
    }

    [Test]
    public async Task UpdateProfileAsync_ValidRequest_UpdatesFullNameAndReturnsAuthUserDto()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ApplicationUser
        {
            Id = userId,
            Email = "owner@kostfinder.com",
            FullName = "Old Name"
        };
        var request = new UpdateProfileRequestDto("  New Name  ");

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync(user);
        _userManagerMock.Setup(m => m.UpdateAsync(user))
            .ReturnsAsync(IdentityResult.Success);
        _userManagerMock.Setup(m => m.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { nameof(UserRole.KostOwner) });

        // Act
        var result = await _authService.UpdateProfileAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Id.Should().Be(userId);
        result.Data.Email.Should().Be("owner@kostfinder.com");
        result.Data.FullName.Should().Be("New Name");
        result.Data.Roles.Should().Contain(nameof(UserRole.KostOwner));
        user.FullName.Should().Be("New Name");
        user.UpdatedAt.Should().NotBeNull();
        _userManagerMock.Verify(m => m.UpdateAsync(user), Times.Once);
    }

    [Test]
    public async Task UpdateProfileAsync_UserNotFound_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync((ApplicationUser?)null);

        // Act
        var result = await _authService.UpdateProfileAsync(
            userId,
            new UpdateProfileRequestDto("New Name")
        );

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Be("User not found.");
    }

    [Test]
    public async Task UpdateProfileAsync_EmptyFullName_ReturnsValidationFailure()
    {
        // Act
        var result = await _authService.UpdateProfileAsync(
            Guid.NewGuid(),
            new UpdateProfileRequestDto("   ")
        );

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().Contain("Full name is required.");
        _userManagerMock.Verify(m => m.FindByIdAsync(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public async Task UpdateProfileAsync_UserManagerUpdateFails_ReturnsValidationFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ApplicationUser
        {
            Id = userId,
            Email = "owner@kostfinder.com",
            FullName = "Old Name"
        };
        var failedUpdate = IdentityResult.Failed(
            new IdentityError { Code = "UpdateFailed", Description = "Store failure." }
        );

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync(user);
        _userManagerMock.Setup(m => m.UpdateAsync(user))
            .ReturnsAsync(failedUpdate);

        // Act
        var result = await _authService.UpdateProfileAsync(
            userId,
            new UpdateProfileRequestDto("New Name")
        );

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Be("Failed to update profile.");
        result.Errors.Should().Contain("Store failure.");
    }

    [Test]
    public async Task ChangePasswordAsync_ValidRequest_ChangesPasswordAndRevokesRefreshTokens()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ApplicationUser
        {
            Id = userId,
            Email = "owner@kostfinder.com",
            FullName = "Owner User"
        };
        var request = new ChangePasswordRequestDto("current-password", "new-password");

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync(user);
        _userManagerMock.Setup(m => m.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        var result = await _authService.ChangePasswordAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeTrue();
        result.Message.Should().Be("Password changed successfully.");
        _userManagerMock.Verify(
            m => m.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword),
            Times.Once
        );
        _refreshTokenRepositoryMock.Verify(
            r => r.RevokeAllByUserIdAsync(userId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Test]
    public async Task ChangePasswordAsync_UserNotFound_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync((ApplicationUser?)null);

        // Act
        var result = await _authService.ChangePasswordAsync(
            userId,
            new ChangePasswordRequestDto("current-password", "new-password")
        );

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Be("User not found.");
    }

    [Test]
    public async Task ChangePasswordAsync_CurrentPasswordIncorrect_ReturnsValidationFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ApplicationUser
        {
            Id = userId,
            Email = "owner@kostfinder.com",
            FullName = "Owner User"
        };
        var request = new ChangePasswordRequestDto("wrong-password", "new-password");
        var failedChange = IdentityResult.Failed(
            new IdentityError { Code = "PasswordMismatch", Description = "Incorrect password." }
        );

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync(user);
        _userManagerMock.Setup(m => m.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword))
            .ReturnsAsync(failedChange);

        // Act
        var result = await _authService.ChangePasswordAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Be("Failed to change password.");
        result.Errors.Should().Contain("Incorrect password.");
        _refreshTokenRepositoryMock.Verify(
            r => r.RevokeAllByUserIdAsync(
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()
            ),
            Times.Never
        );
    }

    [Test]
    public async Task ChangePasswordAsync_NewPasswordSameAsCurrent_ReturnsValidationFailure()
    {
        // Act
        var result = await _authService.ChangePasswordAsync(
            Guid.NewGuid(),
            new ChangePasswordRequestDto("same-password", "same-password")
        );

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().Contain("New password must differ from the current password.");
        _userManagerMock.Verify(m => m.FindByIdAsync(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public async Task ChangePasswordAsync_EmptyNewPassword_ReturnsValidationFailure()
    {
        // Act
        var result = await _authService.ChangePasswordAsync(
            Guid.NewGuid(),
            new ChangePasswordRequestDto("current-password", "")
        );

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().Contain("New password is required.");
        _userManagerMock.Verify(m => m.FindByIdAsync(It.IsAny<string>()), Times.Never);
    }
}
