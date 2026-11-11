using FluentAssertions;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Tests.Infrastructure.Repositories;

[TestFixture]
public class FacilityRepositoryTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private FacilityRepository _repository = null!;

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

        _repository = new FacilityRepository(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    [Test]
    public async Task GetAllAsync_FacilitiesExist_ReturnsAllFacilities()
    {
        // Arrange
        _context.Facilities.AddRange(
            CreateFacility("AC", FacilityCategory.Room, "air-vent"),
            CreateFacility("Wi-Fi", FacilityCategory.Shared, "wifi"),
            CreateFacility("CCTV", FacilityCategory.Environment, "cctv"));
        await _context.SaveChangesAsync();

        // Act
        var facilities = await _repository.GetAllAsync();

        // Assert
        facilities.Should().HaveCount(3);
        facilities.Select(f => f.Name).Should().BeEquivalentTo("AC", "Wi-Fi", "CCTV");
    }

    [Test]
    public async Task GetAllAsync_FacilitiesInAllCategories_ReturnsEveryCategory()
    {
        // Arrange
        _context.Facilities.AddRange(
            CreateFacility("AC", FacilityCategory.Room, "air-vent"),
            CreateFacility("Wi-Fi", FacilityCategory.Shared, "wifi"),
            CreateFacility("CCTV", FacilityCategory.Environment, "cctv"),
            CreateFacility("Pet Friendly", FacilityCategory.Policy, "paw-print"));
        await _context.SaveChangesAsync();

        // Act
        var facilities = await _repository.GetAllAsync();

        // Assert
        facilities.Select(f => f.Category).Distinct().Should().BeEquivalentTo([
            FacilityCategory.Room,
            FacilityCategory.Shared,
            FacilityCategory.Environment,
            FacilityCategory.Policy
        ]);
    }

    [Test]
    public async Task GetAllAsync_NoFacilitiesExist_ReturnsEmptyList()
    {
        // Act
        var facilities = await _repository.GetAllAsync();

        // Assert
        facilities.Should().NotBeNull();
        facilities.Should().BeEmpty();
    }

    [Test]
    public async Task GetAllAsync_FacilityHasCategory_ReturnsCategoryFromStringColumn()
    {
        // Arrange
        _context.Facilities.Add(CreateFacility("Jam Malam", FacilityCategory.Policy, "moon"));
        await _context.SaveChangesAsync();

        // Act
        var facilities = await _repository.GetAllAsync();

        // Assert
        facilities.Should().ContainSingle()
            .Which.Category.Should().Be(FacilityCategory.Policy);
    }

    [Test]
    public async Task GetAllAsync_FacilityHasIcon_ReturnsIconName()
    {
        // Arrange
        _context.Facilities.Add(CreateFacility("Mesin Cuci", FacilityCategory.Shared, "washing-machine"));
        await _context.SaveChangesAsync();

        // Act
        var facilities = await _repository.GetAllAsync();

        // Assert
        facilities.Should().ContainSingle()
            .Which.IconName.Should().Be("washing-machine");
    }

    [Test]
    public async Task GetByIdsAsync_MatchingIdsExist_ReturnsMatchingFacilitiesOrderedById()
    {
        // Arrange
        var ac = CreateFacility("AC", FacilityCategory.Room, "air-vent");
        var wifi = CreateFacility("Wi-Fi", FacilityCategory.Shared, "wifi");
        var cctv = CreateFacility("CCTV", FacilityCategory.Environment, "cctv");
        _context.Facilities.AddRange(ac, wifi, cctv);
        await _context.SaveChangesAsync();

        // Act
        var facilities = await _repository.GetByIdsAsync([cctv.Id, ac.Id, cctv.Id]);

        // Assert
        facilities.Should().HaveCount(2);
        facilities.Select(f => f.Id).Should().ContainInOrder(ac.Id, cctv.Id);
    }

    [Test]
    public async Task GetByIdsAsync_EmptyIds_ReturnsEmptyList()
    {
        // Arrange
        _context.Facilities.Add(CreateFacility("AC", FacilityCategory.Room, "air-vent"));
        await _context.SaveChangesAsync();

        // Act
        var facilities = await _repository.GetByIdsAsync([]);

        // Assert
        facilities.Should().BeEmpty();
    }

    [Test]
    public async Task AddAsync_NewFacility_PersistsFacilityWithGeneratedId()
    {
        // Arrange
        var facility = CreateFacility("Mesin Cuci", FacilityCategory.Shared, "washing-machine");

        // Act
        await _repository.AddAsync(facility);

        // Assert
        facility.Id.Should().BeGreaterThan(0);

        var storedFacility = await _context.Facilities
            .AsNoTracking()
            .SingleAsync(f => f.Name == "Mesin Cuci");

        storedFacility.Category.Should().Be(FacilityCategory.Shared);
        storedFacility.IconName.Should().Be("washing-machine");
    }

    [Test]
    public async Task AddAsync_NewFacility_IsReturnedByGetAllAsync()
    {
        // Arrange
        var facility = CreateFacility("CCTV", FacilityCategory.Environment, "cctv");

        // Act
        await _repository.AddAsync(facility);
        var facilities = await _repository.GetAllAsync();

        // Assert
        facilities.Should().ContainSingle()
            .Which.Name.Should().Be("CCTV");
    }

    [Test]
    public async Task FacilityNameExistsAsync_NameExists_ReturnsTrue()
    {
        // Arrange
        _context.Facilities.Add(CreateFacility("AC", FacilityCategory.Room, "air-vent"));
        await _context.SaveChangesAsync();

        // Act
        var exists = await _repository.FacilityNameExistsAsync("AC");

        // Assert
        exists.Should().BeTrue();
    }

    [Test]
    public async Task FacilityNameExistsAsync_DifferentCasingAndPadding_ReturnsTrue()
    {
        // Arrange
        _context.Facilities.Add(CreateFacility("Mesin Cuci", FacilityCategory.Shared, "washing-machine"));
        await _context.SaveChangesAsync();

        // Act
        var exists = await _repository.FacilityNameExistsAsync("  mesin cuci  ");

        // Assert
        exists.Should().BeTrue();
    }

    [Test]
    public async Task FacilityNameExistsAsync_NameDoesNotExist_ReturnsFalse()
    {
        // Arrange
        _context.Facilities.Add(CreateFacility("AC", FacilityCategory.Room, "air-vent"));
        await _context.SaveChangesAsync();

        // Act
        var exists = await _repository.FacilityNameExistsAsync("Wi-Fi");

        // Assert
        exists.Should().BeFalse();
    }

    [Test]
    public async Task FacilityNameExistsAsync_NoFacilities_ReturnsFalse()
    {
        // Act
        var exists = await _repository.FacilityNameExistsAsync("AC");

        // Assert
        exists.Should().BeFalse();
    }

    private static Facility CreateFacility(string name, FacilityCategory category, string iconName)
    {
        return new Facility
        {
            Name = name,
            Category = category,
            IconName = iconName
        };
    }
}
