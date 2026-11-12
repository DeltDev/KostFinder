using FluentAssertions;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Models;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;


namespace KostFinder.Tests.Infrastructure.Repositories;

[TestFixture]
public class RefreshTokenRepositoryTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private RefreshTokenRepository _repository = null!;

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

        _repository = new RefreshTokenRepository(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    [Test]
    public async Task GetByTokenAsync_TokenExists_ReturnsExpectedRefreshToken()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ApplicationUser { Id = userId, Email = "user@test.com", FullName = "Test User" };
        _context.Users.Add(user);

        var token = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Token = "existing-token-abc",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        };
        _context.RefreshTokens.Add(token);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByTokenAsync("existing-token-abc");

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(token.Id);
        result.Token.Should().Be("existing-token-abc");
        result.UserId.Should().Be(userId);
    }

    [Test]
    public async Task GetByTokenAsync_TokenDoesNotExist_ReturnsNull()
    {
        // Act
        var result = await _repository.GetByTokenAsync("nonexistent-token");

        // Assert
        result.Should().BeNull();
    }

    [Test]
    public async Task AddAsync_ValidRefreshToken_PersistsEntityToDatabase()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ApplicationUser { Id = userId, Email = "user@test.com", FullName = "Test User" };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var newToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Token = "new-persisted-token",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        };

        // Act
        await _repository.AddAsync(newToken);

        // Assert
        var entityInDb = await _context.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == "new-persisted-token");
        entityInDb.Should().NotBeNull();
        entityInDb!.UserId.Should().Be(userId);
    }

    [Test]
    public async Task UpdateAsync_ModifiedRefreshToken_UpdatesEntityInDatabase()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ApplicationUser { Id = userId, Email = "user@test.com", FullName = "Test User" };
        _context.Users.Add(user);

        var token = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Token = "token-to-update",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        };
        _context.RefreshTokens.Add(token);
        await _context.SaveChangesAsync();

        // Act
        token.Token = "updated-token";
        token.RevokedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(token);

        // Assert
        var updated = await _context.RefreshTokens.FirstAsync(rt => rt.Id == token.Id);
        updated.Token.Should().Be("updated-token");
        updated.IsRevoked.Should().BeTrue();
        updated.RevokedAt.Should().NotBeNull();
    }

    [Test]
    public async Task RevokeAllByUserIdAsync_ActiveTokensExist_RevokesOnlyUsersActiveTokens()
    {
        // Arrange
        var targetUserId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var targetUser = new ApplicationUser { Id = targetUserId, UserName = "target@test.com", Email = "target@test.com", FullName = "Target" };
        var otherUser = new ApplicationUser { Id = otherUserId, UserName = "other@test.com", Email = "other@test.com", FullName = "Other" };
        _context.Users.AddRange(targetUser, otherUser);

        var initialRevokedAt = DateTime.UtcNow.AddDays(-1);
        var activeToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = targetUserId,
            Token = "target-active",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        };
        var alreadyRevokedToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = targetUserId,
            Token = "target-revoked",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow.AddDays(-2),
            RevokedAt = initialRevokedAt
        };
        var otherUserToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = otherUserId,
            Token = "other-active",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        };

        _context.RefreshTokens.AddRange(activeToken, alreadyRevokedToken, otherUserToken);
        await _context.SaveChangesAsync();

        var revokedAt = DateTime.UtcNow;

        // Act
        await _repository.RevokeAllByUserIdAsync(targetUserId, revokedAt);

        // Assert
        var dbTargetActive = await _context.RefreshTokens.FirstAsync(rt => rt.Id == activeToken.Id);
        var dbTargetRevoked = await _context.RefreshTokens.FirstAsync(rt => rt.Id == alreadyRevokedToken.Id);
        var dbOtherActive = await _context.RefreshTokens.FirstAsync(rt => rt.Id == otherUserToken.Id);

        dbTargetActive.RevokedAt.Should().Be(revokedAt);
        dbTargetRevoked.RevokedAt.Should().Be(initialRevokedAt);
        dbOtherActive.RevokedAt.Should().BeNull();
    }
}

