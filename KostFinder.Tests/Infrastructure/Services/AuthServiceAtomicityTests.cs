using FluentAssertions;
using KostFinder.Application.Configurations;
using KostFinder.Application.DTOs.Auth;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Application.Validators.Auth;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Models;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Repositories;
using KostFinder.Infrastructure.Services;
using KostFinder.Tests.Support;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Moq;

namespace KostFinder.Tests.Infrastructure.Services;

/// <summary>
///     Proves that changing a password and revoking the user's refresh tokens is atomic: when the revocation
///     fails, the password change is rolled back and the old password stays valid.
/// </summary>
[TestFixture]
public class AuthServiceAtomicityTests
{
    private const string OldPassword = "OldPassword123";
    private const string NewPassword = "NewPassword123";

    private SqliteTestDatabase _database = null!;
    private Mock<IJwtTokenService> _jwtTokenServiceMock = null!;
    private IOptions<JwtOptions> _jwtOptions = null!;

    [SetUp]
    public void SetUp()
    {
        _database = new SqliteTestDatabase();
        _jwtTokenServiceMock = new Mock<IJwtTokenService>();
        _jwtOptions = Options.Create(new JwtOptions
        {
            SecretKey = "super-secret-key-for-testing-purposes-only!",
            Issuer = "KostFinderTest",
            Audience = "KostFinderTestClient",
            ExpiryInMinutes = 60,
            RefreshTokenExpiryInDays = 7
        });
    }

    [TearDown]
    public void TearDown() => _database.Dispose();

    [Test]
    public async Task ChangePasswordAsync_TokenRevocationSaveFails_DoesNotChangePassword()
    {
        // Arrange
        var userId = await SeedUserWithActiveRefreshTokenAsync();

        using var context = _database.CreateContext(
            new FailOnSaveInterceptor(typeof(RefreshToken)));
        var service = new AuthService(
            IdentityTestFactory.CreateUserManager(context),
            _jwtTokenServiceMock.Object,
            _jwtOptions,
            new RefreshTokenRepository(context),
            new TransactionManager(context),
            new UpdateProfileRequestDtoValidator(),
            new ChangePasswordRequestDtoValidator());

        var request = new ChangePasswordRequestDto(OldPassword, NewPassword);

        // Act
        var act = () => service.ChangePasswordAsync(userId, request);

        // Assert
        await act.Should().ThrowAsync<SimulatedDatabaseFailureException>();

        using var assertionContext = _database.CreateContext();
        var assertionUserManager = IdentityTestFactory.CreateUserManager(assertionContext);
        var storedUser = await assertionUserManager.FindByIdAsync(userId.ToString());

        (await assertionUserManager.CheckPasswordAsync(storedUser!, OldPassword)).Should().BeTrue(
            "changing the password and revoking the existing refresh tokens must be one atomic operation");
    }

    [Test]
    public async Task ChangePasswordAsync_ValidRequest_ChangesPasswordAndRevokesTokens()
    {
        // Arrange
        var userId = await SeedUserWithActiveRefreshTokenAsync();

        using var context = _database.CreateContext();
        var service = new AuthService(
            IdentityTestFactory.CreateUserManager(context),
            _jwtTokenServiceMock.Object,
            _jwtOptions,
            new RefreshTokenRepository(context),
            new TransactionManager(context),
            new UpdateProfileRequestDtoValidator(),
            new ChangePasswordRequestDtoValidator());

        var request = new ChangePasswordRequestDto(OldPassword, NewPassword);

        // Act
        var result = await service.ChangePasswordAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();

        using var assertionContext = _database.CreateContext();
        var assertionUserManager = IdentityTestFactory.CreateUserManager(assertionContext);
        var storedUser = await assertionUserManager.FindByIdAsync(userId.ToString());

        (await assertionUserManager.CheckPasswordAsync(storedUser!, NewPassword)).Should().BeTrue(
            "a successful password change must be committed, not rolled back when the transaction is disposed");
        (await assertionUserManager.CheckPasswordAsync(storedUser!, OldPassword)).Should().BeFalse();

        var storedToken = await assertionContext.RefreshTokens
            .SingleAsync(token => token.UserId == userId);

        storedToken.RevokedAt.Should().NotBeNull(
            "the password change and the token revocation are committed together");
    }

    private async Task<Guid> SeedUserWithActiveRefreshTokenAsync()
    {
        using var context = _database.CreateContext();
        var userManager = IdentityTestFactory.CreateUserManager(context);

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "password.user@kostfinder.test",
            Email = "password.user@kostfinder.test",
            FullName = "Password User",
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(user, OldPassword);
        createResult.Succeeded.Should().BeTrue();

        context.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = Guid.NewGuid().ToString("N"),
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync();

        return user.Id;
    }
}
