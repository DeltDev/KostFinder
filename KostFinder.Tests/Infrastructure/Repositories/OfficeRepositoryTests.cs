using FluentAssertions;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Tests.Infrastructure.Repositories;

[TestFixture]
public class OfficeRepositoryTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private OfficeRepository _repository = null!;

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

        _repository = new OfficeRepository(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    [Test]
    public async Task GetActiveAsync_MixedActiveAndInactiveOffices_ReturnsOnlyActiveOfficesOrderedByName()
    {
        // Arrange
        _context.Offices.AddRange(
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Zebra Office",
                Address = "Addr 1",
                City = "Salatiga",
                Latitude = -7.35m,
                Longitude = 110.50m,
                IsActive = true
            },
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Alpha Office",
                Address = "Addr 2",
                City = "Semarang",
                Latitude = -6.96m,
                Longitude = 110.33m,
                IsActive = true
            },
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Closed Office",
                Address = "Addr 3",
                City = "Bandung",
                Latitude = -6.89m,
                Longitude = 107.58m,
                IsActive = false
            });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetActiveAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Select(o => o.Name).Should().ContainInOrder("Alpha Office", "Zebra Office");
    }

    [Test]
    public async Task GetAllAsync_MixedActiveAndInactiveOffices_ReturnsAllOfficesOrderedByName()
    {
        // Arrange
        _context.Offices.AddRange(
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Zebra Office",
                Address = "Addr 1",
                City = "Salatiga",
                Latitude = -7.35m,
                Longitude = 110.50m,
                IsActive = true
            },
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Alpha Office",
                Address = "Addr 2",
                City = "Semarang",
                Latitude = -6.96m,
                Longitude = 110.33m,
                IsActive = true
            },
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Closed Office",
                Address = "Addr 3",
                City = "Bandung",
                Latitude = -6.89m,
                Longitude = 107.58m,
                IsActive = false
            });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(3);
        result.Select(o => o.Name).Should().ContainInOrder("Alpha Office", "Closed Office", "Zebra Office");
    }

    [Test]
    public async Task GetAllAsync_NoOfficesExist_ReturnsEmptyList()
    {
        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().BeEmpty();
    }
}
