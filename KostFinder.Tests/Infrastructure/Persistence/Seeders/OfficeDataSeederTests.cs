using FluentAssertions;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Persistence.Seeders;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace KostFinder.Tests.Infrastructure.Persistence.Seeders;

[TestFixture]
public class OfficeDataSeederTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private OfficeDataSeeder _seeder = null!;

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

        _seeder = new OfficeDataSeeder(_context, NullLogger<OfficeDataSeeder>.Instance);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    [Test]
    public async Task SeedAsync_EmptyDatabase_SeedsFourFormulatrixOffices()
    {
        // Act
        await _seeder.SeedAsync();

        // Assert
        var offices = await _context.Offices.OrderBy(o => o.Name).ToListAsync();
        offices.Should().HaveCount(4);
        offices.Should().OnlyContain(o => o.IsActive);
        offices.Select(o => o.Name).Should().BeEquivalentTo(
            "Formulatrix New Building (PT. Promanufacture Indonesia) Salatiga",
            "PT. Formulatrix Indonesia Salatiga",
            "PT. Promanufacture Indonesia Semarang",
            "Formulatrix Bandung Innovation Lab");
    }

    [Test]
    public async Task SeedAsync_AlreadySeeded_DoesNotDuplicateOffices()
    {
        // Arrange
        await _seeder.SeedAsync();

        // Act
        await _seeder.SeedAsync();

        // Assert
        var count = await _context.Offices.CountAsync();
        count.Should().Be(4);
    }

    [Test]
    public async Task SeedAsync_SoftDeletedDefaultOfficeExists_DoesNotReseedDeletedOffice()
    {
        // Arrange
        await _seeder.SeedAsync();
        var officeToDelete = await _context.Offices
            .FirstAsync(o => o.Name == "Formulatrix Bandung Innovation Lab");
        officeToDelete.DeletedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        // Act
        await _seeder.SeedAsync();

        // Assert
        var activeCount = await _context.Offices.CountAsync();
        var totalCount = await _context.Offices.IgnoreQueryFilters().CountAsync();
        activeCount.Should().Be(3);
        totalCount.Should().Be(4);
    }
}
