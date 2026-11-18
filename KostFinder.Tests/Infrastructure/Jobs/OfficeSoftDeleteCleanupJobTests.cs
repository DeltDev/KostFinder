using FluentAssertions;
using KostFinder.Application.Configurations;
using KostFinder.Application.Interfaces.Jobs;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Jobs;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace KostFinder.Tests.Infrastructure.Jobs;

[TestFixture]
public class OfficeSoftDeleteCleanupJobTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private Mock<ILogger<OfficeSoftDeleteCleanupJob>> _loggerMock = null!;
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

        _loggerMock = new Mock<ILogger<OfficeSoftDeleteCleanupJob>>();
        _options = new SoftDeleteCleanupOptions
        {
            Office = new FeatureCleanupOptions
            {
                RetentionDays = 30,
                BatchSize = 100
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
    public async Task ExecuteAsync_ExpiredOfficesExist_DeletesOffices()
    {
        // Arrange
        var expiredOffice = new Office
        {
            Id = Guid.NewGuid(),
            Name = "Expired Office",
            Address = "Office Address",
            City = "Jakarta",
            DeletedAt = DateTime.UtcNow.AddDays(-40)
        };
        _context.Offices.Add(expiredOffice);
        await _context.SaveChangesAsync();

        var job = new OfficeSoftDeleteCleanupJob(
            _context,
            Options.Create(_options),
            _loggerMock.Object);

        // Act
        var result = await job.ExecuteAsync(CancellationToken.None);

        // Assert
        result.Should().Be(1);

        var remainingOffices = await _context.Offices.IgnoreQueryFilters().ToListAsync();
        remainingOffices.Should().BeEmpty();
    }

    [Test]
    public async Task ExecuteAsync_OfficesWithinRetention_DoesNotDeleteOffices()
    {
        // Arrange
        var recentOffice = new Office
        {
            Id = Guid.NewGuid(),
            Name = "Recent Office",
            Address = "Office Address",
            City = "Jakarta",
            DeletedAt = DateTime.UtcNow.AddDays(-15) // within 30 days
        };
        _context.Offices.Add(recentOffice);
        await _context.SaveChangesAsync();

        var job = new OfficeSoftDeleteCleanupJob(
            _context,
            Options.Create(_options),
            _loggerMock.Object);

        // Act
        var result = await job.ExecuteAsync(CancellationToken.None);

        // Assert
        result.Should().Be(0);

        var remainingOffices = await _context.Offices.IgnoreQueryFilters().ToListAsync();
        remainingOffices.Should().HaveCount(1);
    }
}
