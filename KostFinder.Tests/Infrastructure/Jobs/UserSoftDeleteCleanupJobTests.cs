using FluentAssertions;
using KostFinder.Application.Configurations;
using KostFinder.Application.Interfaces.Jobs;
using KostFinder.Infrastructure.Models;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Jobs;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace KostFinder.Tests.Infrastructure.Jobs;

[TestFixture]
public class UserSoftDeleteCleanupJobTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private Mock<ILogger<UserSoftDeleteCleanupJob>> _loggerMock = null!;
    private SoftDeleteCleanupOptions _options = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var dbOptions = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new AppDbContext(dbOptions);
        _context.Database.EnsureCreated();

        _loggerMock = new Mock<ILogger<UserSoftDeleteCleanupJob>>();
        _options = new SoftDeleteCleanupOptions
        {
            User = new FeatureCleanupOptions
            {
                RetentionDays = 90,
                BatchSize = 50
            }
        };
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    [Test]
    public async Task ExecuteAsync_ExpiredUsersExist_DeletesUsers()
    {
        // Arrange
        var expiredUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "expired@test.com",
            Email = "expired@test.com",
            FullName = "Expired User",
            IsDeleted = true,
            DeletedAt = DateTime.UtcNow.AddDays(-100)
        };
        _context.Users.Add(expiredUser);
        await _context.SaveChangesAsync();

        var job = new UserSoftDeleteCleanupJob(
            _context,
            Options.Create(_options),
            _loggerMock.Object);

        // Act
        var result = await job.ExecuteAsync(CancellationToken.None);

        // Assert
        result.Should().Be(1);

        var remainingUsers = await _context.Users.IgnoreQueryFilters().ToListAsync();
        remainingUsers.Should().BeEmpty();
    }

    [Test]
    public async Task ExecuteAsync_UsersWithinRetention_DoesNotDeleteUsers()
    {
        // Arrange
        var recentDeletedUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "recent@test.com",
            Email = "recent@test.com",
            FullName = "Recent User",
            IsDeleted = true,
            DeletedAt = DateTime.UtcNow.AddDays(-30) // within 90 days
        };
        _context.Users.Add(recentDeletedUser);
        await _context.SaveChangesAsync();

        var job = new UserSoftDeleteCleanupJob(
            _context,
            Options.Create(_options),
            _loggerMock.Object);

        // Act
        var result = await job.ExecuteAsync(CancellationToken.None);

        // Assert
        result.Should().Be(0);

        var remainingUsers = await _context.Users.IgnoreQueryFilters().ToListAsync();
        remainingUsers.Should().HaveCount(1);
    }
}
