using FluentAssertions;
using KostFinder.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace KostFinder.Tests.Infrastructure.Persistence;

[TestFixture]
public class DatabaseInitializerTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private DatabaseInitializer _initializer = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new AppDbContext(options);
        _initializer = new DatabaseInitializer(_context, NullLogger<DatabaseInitializer>.Instance);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    [Test]
    public async Task InitializeAsync_EmptyDatabase_CreatesSchemaAndAppliesAllMigrations()
    {
        // Act
        await _initializer.InitializeAsync();

        // Assert
        var appliedMigrations = await _context.Database.GetAppliedMigrationsAsync();
        var expectedMigrations = _context.Database.GetMigrations();

        appliedMigrations.Should().BeEquivalentTo(expectedMigrations);

        var facilityCount = await _context.Facilities.CountAsync();
        facilityCount.Should().Be(0);
    }

    [Test]
    public async Task InitializeAsync_AlreadyMigrated_DoesNotThrow()
    {
        // Arrange
        await _context.Database.MigrateAsync();

        // Act
        var act = () => _initializer.InitializeAsync();

        // Assert
        await act.Should().NotThrowAsync();
    }
}
