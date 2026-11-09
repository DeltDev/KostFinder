using FluentAssertions;
using KostFinder.Application.Configurations;
using KostFinder.Application.DTOs.Auth;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Models;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;

namespace KostFinder.Tests.Infrastructure.Services;

[TestFixture]
public class AuthServiceTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private Mock<UserManager<ApplicationUser>> _userManagerMock = null!;
    private Mock<IJwtTokenService> _jwtTokenServiceMock = null!;
    private IOptions<JwtOptions> _jwtOptions = null!;
    private AuthService _authService = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();

        var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
        _userManagerMock = new Mock<UserManager<ApplicationUser>>(
            userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!
        );

        _jwtTokenServiceMock = new Mock<IJwtTokenService>();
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
            _context
        );
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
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
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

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

        var savedToken = await _context.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == "refresh-token-123");
        savedToken.Should().NotBeNull();
        savedToken!.UserId.Should().Be(userId);
        savedToken.IsActive.Should().BeTrue();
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

        // Add user to DB to satisfy foreign key
        _context.Users.Add(user);
        var initialRefreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Token = "old-refresh-token",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        };
        _context.RefreshTokens.Add(initialRefreshToken);
        await _context.SaveChangesAsync();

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

        // Old token must be revoked and replaced
        var oldTokenInDb = await _context.RefreshTokens.FirstAsync(rt => rt.Token == "old-refresh-token");
        oldTokenInDb.IsRevoked.Should().BeTrue();
        oldTokenInDb.ReplacedByToken.Should().Be("new-refresh-token");

        // New token must exist and be active
        var newTokenInDb = await _context.RefreshTokens.FirstAsync(rt => rt.Token == "new-refresh-token");
        newTokenInDb.IsActive.Should().BeTrue();
        newTokenInDb.UserId.Should().Be(userId);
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
    }

    [Test]
    public async Task RefreshTokenAsync_TokenDoesNotExist_ReturnsFailure()
    {
        // Arrange
        var request = new RefreshTokenRequestDto { RefreshToken = "nonexistent-token" };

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
        var userId = Guid.NewGuid();
        var user = new ApplicationUser
        {
            Id = userId,
            Email = "admin@kostfinder.com",
            FullName = "Admin User"
        };
        _context.Users.Add(user);
        var expiredToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Token = "expired-token",
            ExpiresAt = DateTime.UtcNow.AddMinutes(-10),
            CreatedAt = DateTime.UtcNow.AddDays(-7)
        };
        _context.RefreshTokens.Add(expiredToken);
        await _context.SaveChangesAsync();

        var request = new RefreshTokenRequestDto { RefreshToken = "expired-token" };

        // Act
        var result = await _authService.RefreshTokenAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Invalid or expired refresh token.");
    }

    [Test]
    public async Task RefreshTokenAsync_RevokedToken_ReturnsFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ApplicationUser
        {
            Id = userId,
            Email = "admin@kostfinder.com",
            FullName = "Admin User"
        };
        _context.Users.Add(user);
        var revokedToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Token = "revoked-token",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow,
            RevokedAt = DateTime.UtcNow.AddMinutes(-5)
        };
        _context.RefreshTokens.Add(revokedToken);
        await _context.SaveChangesAsync();

        var request = new RefreshTokenRequestDto { RefreshToken = "revoked-token" };

        // Act
        var result = await _authService.RefreshTokenAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Invalid or expired refresh token.");
    }

    [Test]
    public async Task RevokeTokenAsync_ValidActiveToken_RevokesTokenSuccessfully()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ApplicationUser
        {
            Id = userId,
            Email = "admin@kostfinder.com",
            FullName = "Admin User"
        };
        _context.Users.Add(user);
        var token = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Token = "token-to-revoke",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        };
        _context.RefreshTokens.Add(token);
        await _context.SaveChangesAsync();

        var request = new RevokeTokenRequestDto { RefreshToken = "token-to-revoke" };

        // Act
        var result = await _authService.RevokeTokenAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("Token revoked successfully.");

        var tokenInDb = await _context.RefreshTokens.FirstAsync(rt => rt.Token == "token-to-revoke");
        tokenInDb.IsRevoked.Should().BeTrue();
        tokenInDb.RevokedAt.Should().NotBeNull();
    }

    [Test]
    public async Task RevokeTokenAsync_TokenDoesNotExist_ReturnsFailure()
    {
        // Arrange
        var request = new RevokeTokenRequestDto { RefreshToken = "nonexistent-token" };

        // Act
        var result = await _authService.RevokeTokenAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Refresh token not found.");
    }

    [Test]
    public async Task RevokeTokenAsync_AlreadyRevokedToken_ReturnsFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ApplicationUser
        {
            Id = userId,
            Email = "admin@kostfinder.com",
            FullName = "Admin User"
        };
        _context.Users.Add(user);
        var token = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Token = "already-revoked-token",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow,
            RevokedAt = DateTime.UtcNow.AddHours(-1)
        };
        _context.RefreshTokens.Add(token);
        await _context.SaveChangesAsync();

        var request = new RevokeTokenRequestDto { RefreshToken = "already-revoked-token" };

        // Act
        var result = await _authService.RevokeTokenAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Refresh token is already revoked.");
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
}
