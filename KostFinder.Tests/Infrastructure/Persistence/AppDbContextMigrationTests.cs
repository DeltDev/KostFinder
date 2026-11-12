using FluentAssertions;
using KostFinder.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Tests.Infrastructure.Persistence;

/// <summary>
///     Proves that the EF Core migrations shipped with the current branch build the schema from an empty
///     database, which is what the host relies on when it starts against a new database file.
/// </summary>
[TestFixture]
public class AppDbContextMigrationTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new AppDbContext(options);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    [Test]
    public async Task MigrateAsync_EmptyDatabase_AppliesAllMigrationsAndCreatesEmptyFacilitiesTable()
    {
        // Act
        await _context.Database.MigrateAsync();

        // Assert
        var appliedMigrations = await _context.Database.GetAppliedMigrationsAsync();
        var expectedMigrations = _context.Database.GetMigrations();

        appliedMigrations.Should().BeEquivalentTo(expectedMigrations);

        var facilityCount = await _context.Facilities.CountAsync();
        facilityCount.Should().Be(0);
    }

    [Test]
    public async Task MigrateAsync_AlreadyMigrated_DoesNotThrow()
    {
        // Arrange
        await _context.Database.MigrateAsync();

        // Act
        var act = () => _context.Database.MigrateAsync();

        // Assert
        await act.Should().NotThrowAsync();
    }
}
