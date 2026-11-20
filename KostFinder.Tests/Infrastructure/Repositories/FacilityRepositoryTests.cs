using FluentAssertions;
using KostFinder.Application.DTOs.Facilities;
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
    public async Task GetPagedAsync_NoQueryProvided_ReturnsAllFacilitiesOrderedByName()
    {
        // Arrange
        _context.Facilities.AddRange(
            CreateFacility("Wi-Fi", FacilityCategory.Shared, "wifi"),
            CreateFacility("AC", FacilityCategory.Room, "air-vent"),
            CreateFacility("CCTV", FacilityCategory.Environment, "cctv"),
            CreateFacility("Kasur", FacilityCategory.Room, "bed-double"),
            CreateFacility("Dapur", FacilityCategory.Shared, "cooking-pot"),
            CreateFacility("Jam Malam", FacilityCategory.Policy, "moon"),
            CreateFacility("Parkir", FacilityCategory.Shared, "car"));
        await _context.SaveChangesAsync();

        // Act
        var page = await _repository.GetPagedAsync(new FacilityQueryDto());

        // Assert
        page.Items.Should().HaveCount(7);
        page.Items.Select(f => f.Name).Should().ContainInOrder(
            "AC", "CCTV", "Dapur", "Jam Malam", "Kasur", "Parkir", "Wi-Fi");
        page.PageNumber.Should().Be(1);
        page.PageSize.Should().Be(100);
        page.TotalCount.Should().Be(7);
        page.TotalPages.Should().Be(1);
        page.HasPreviousPage.Should().BeFalse();
        page.HasNextPage.Should().BeFalse();
    }

    [Test]
    public async Task GetPagedAsync_SecondPageRequested_ReturnsRemainingFacilities()
    {
        // Arrange
        _context.Facilities.AddRange(
            CreateFacility("Wi-Fi", FacilityCategory.Shared, "wifi"),
            CreateFacility("AC", FacilityCategory.Room, "air-vent"),
            CreateFacility("CCTV", FacilityCategory.Environment, "cctv"),
            CreateFacility("Kasur", FacilityCategory.Room, "bed-double"),
            CreateFacility("Dapur", FacilityCategory.Shared, "cooking-pot"),
            CreateFacility("Jam Malam", FacilityCategory.Policy, "moon"),
            CreateFacility("Parkir", FacilityCategory.Shared, "car"));
        await _context.SaveChangesAsync();

        // Act
        var page = await _repository.GetPagedAsync(new FacilityQueryDto { PageNumber = 2, PageSize = 5 });

        // Assert
        page.Items.Should().HaveCount(2);
        page.Items.Select(f => f.Name).Should().ContainInOrder("Parkir", "Wi-Fi");
        page.PageNumber.Should().Be(2);
        page.TotalCount.Should().Be(7);
        page.HasPreviousPage.Should().BeTrue();
        page.HasNextPage.Should().BeFalse();
    }

    [Test]
    public async Task GetPagedAsync_PageNumberBelowOne_ReturnsFirstPage()
    {
        // Arrange
        _context.Facilities.AddRange(
            CreateFacility("AC", FacilityCategory.Room, "air-vent"),
            CreateFacility("Wi-Fi", FacilityCategory.Shared, "wifi"));
        await _context.SaveChangesAsync();

        // Act
        var page = await _repository.GetPagedAsync(new FacilityQueryDto { PageNumber = 0 });

        // Assert
        page.PageNumber.Should().Be(1);
        page.Items.Should().HaveCount(2);
    }

    [Test]
    public async Task GetPagedAsync_PageBeyondLastPage_ReturnsEmptyItemsWithTotalCount()
    {
        // Arrange
        _context.Facilities.AddRange(
            CreateFacility("AC", FacilityCategory.Room, "air-vent"),
            CreateFacility("Wi-Fi", FacilityCategory.Shared, "wifi"));
        await _context.SaveChangesAsync();

        // Act
        var page = await _repository.GetPagedAsync(new FacilityQueryDto { PageNumber = 9 });

        // Assert
        page.Items.Should().BeEmpty();
        page.TotalCount.Should().Be(2);
        page.TotalPages.Should().Be(1);
        page.HasNextPage.Should().BeFalse();
    }

    [Test]
    public async Task GetPagedAsync_SearchTermProvided_MatchesNameIgnoringCasingAndPadding()
    {
        // Arrange
        _context.Facilities.AddRange(
            CreateFacility("Mesin Cuci", FacilityCategory.Shared, "washing-machine"),
            CreateFacility("AC", FacilityCategory.Room, "air-vent"),
            CreateFacility("Wi-Fi", FacilityCategory.Shared, "wifi"));
        await _context.SaveChangesAsync();

        // Act
        var page = await _repository.GetPagedAsync(new FacilityQueryDto { SearchTerm = "  mesin  " });

        // Assert
        page.Items.Should().ContainSingle()
            .Which.Name.Should().Be("Mesin Cuci");
        page.TotalCount.Should().Be(1);
    }

    [Test]
    public async Task GetPagedAsync_SearchTermMatchesPartOfName_ReturnsEveryMatch()
    {
        // Arrange
        _context.Facilities.AddRange(
            CreateFacility("AC", FacilityCategory.Room, "air-vent"),
            CreateFacility("AC Kipas", FacilityCategory.Room, "air-vent"),
            CreateFacility("Wi-Fi", FacilityCategory.Shared, "wifi"));
        await _context.SaveChangesAsync();

        // Act
        var page = await _repository.GetPagedAsync(new FacilityQueryDto { SearchTerm = "ac" });

        // Assert
        page.Items.Select(f => f.Name).Should().BeEquivalentTo("AC", "AC Kipas");
        page.TotalCount.Should().Be(2);
    }

    [Test]
    public async Task GetPagedAsync_EmptySearchTerm_ReturnsEveryFacility()
    {
        // Arrange
        _context.Facilities.AddRange(
            CreateFacility("AC", FacilityCategory.Room, "air-vent"),
            CreateFacility("Wi-Fi", FacilityCategory.Shared, "wifi"));
        await _context.SaveChangesAsync();

        // Act
        var page = await _repository.GetPagedAsync(new FacilityQueryDto { SearchTerm = "   " });

        // Assert
        page.Items.Should().HaveCount(2);
        page.TotalCount.Should().Be(2);
    }

    [Test]
    public async Task GetPagedAsync_SearchTermWithoutMatch_ReturnsEmptyPage()
    {
        // Arrange
        _context.Facilities.Add(CreateFacility("AC", FacilityCategory.Room, "air-vent"));
        await _context.SaveChangesAsync();

        // Act
        var page = await _repository.GetPagedAsync(new FacilityQueryDto { SearchTerm = "kolam" });

        // Assert
        page.Items.Should().BeEmpty();
        page.TotalCount.Should().Be(0);
        page.TotalPages.Should().Be(0);
    }

    [Test]
    public async Task GetPagedAsync_CategoryProvided_ReturnsOnlyThatCategory()
    {
        // Arrange
        _context.Facilities.AddRange(
            CreateFacility("AC", FacilityCategory.Room, "air-vent"),
            CreateFacility("Kasur", FacilityCategory.Room, "bed-double"),
            CreateFacility("Wi-Fi", FacilityCategory.Shared, "wifi"),
            CreateFacility("CCTV", FacilityCategory.Environment, "cctv"));
        await _context.SaveChangesAsync();

        // Act
        var page = await _repository.GetPagedAsync(new FacilityQueryDto { Category = FacilityCategory.Room });

        // Assert
        page.Items.Should().HaveCount(2);
        page.Items.Should().OnlyContain(f => f.Category == FacilityCategory.Room);
        page.TotalCount.Should().Be(2);
    }

    [Test]
    public async Task GetPagedAsync_NoCategoryProvided_ReturnsEveryCategory()
    {
        // Arrange
        _context.Facilities.AddRange(
            CreateFacility("AC", FacilityCategory.Room, "air-vent"),
            CreateFacility("Wi-Fi", FacilityCategory.Shared, "wifi"),
            CreateFacility("CCTV", FacilityCategory.Environment, "cctv"),
            CreateFacility("Pet Friendly", FacilityCategory.Policy, "paw-print"));
        await _context.SaveChangesAsync();

        // Act
        var page = await _repository.GetPagedAsync(new FacilityQueryDto { Category = null });

        // Assert
        page.Items.Select(f => f.Category).Distinct().Should().BeEquivalentTo([
            FacilityCategory.Room,
            FacilityCategory.Shared,
            FacilityCategory.Environment,
            FacilityCategory.Policy
        ]);
    }

    [Test]
    public async Task GetPagedAsync_SearchAndCategoryProvided_AppliesBothFilters()
    {
        // Arrange
        _context.Facilities.AddRange(
            CreateFacility("AC", FacilityCategory.Room, "air-vent"),
            CreateFacility("AC Sentral", FacilityCategory.Shared, "air-vent"),
            CreateFacility("Wi-Fi", FacilityCategory.Room, "wifi"));
        await _context.SaveChangesAsync();

        // Act
        var page = await _repository.GetPagedAsync(new FacilityQueryDto
        {
            SearchTerm = "ac",
            Category = FacilityCategory.Room
        });

        // Assert
        page.Items.Should().ContainSingle()
            .Which.Name.Should().Be("AC");
        page.TotalCount.Should().Be(1);
    }

    [Test]
    public async Task GetPagedAsync_FacilityReturned_CarriesCategoryAndIcon()
    {
        // Arrange
        _context.Facilities.Add(CreateFacility("Mesin Cuci", FacilityCategory.Shared, "washing-machine"));
        await _context.SaveChangesAsync();

        // Act
        var page = await _repository.GetPagedAsync(new FacilityQueryDto());

        // Assert
        page.Items.Should().ContainSingle();
        page.Items[0].Category.Should().Be(FacilityCategory.Shared);
        page.Items[0].IconName.Should().Be("washing-machine");
    }

    [Test]
    public async Task GetPagedAsync_NoFacilitiesExist_ReturnsEmptyPage()
    {
        // Act
        var page = await _repository.GetPagedAsync(new FacilityQueryDto());

        // Assert
        page.Items.Should().NotBeNull();
        page.Items.Should().BeEmpty();
        page.TotalCount.Should().Be(0);
        page.TotalPages.Should().Be(0);
    }

    [Test]
    public async Task CountAsync_FacilitiesExist_ReturnsTotalFacilityCount()
    {
        // Arrange
        _context.Facilities.AddRange(
            CreateFacility("AC", FacilityCategory.Room, "air-vent"),
            CreateFacility("Wi-Fi", FacilityCategory.Shared, "wifi"),
            CreateFacility("CCTV", FacilityCategory.Environment, "cctv"));
        await _context.SaveChangesAsync();

        // Act
        var count = await _repository.CountAsync();

        // Assert
        count.Should().Be(3);
    }

    [Test]
    public async Task CountAsync_NoFacilities_ReturnsZero()
    {
        // Act
        var count = await _repository.CountAsync();

        // Assert
        count.Should().Be(0);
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
    public async Task AddAsync_NewFacility_IsReturnedByGetPagedAsync()
    {
        // Arrange
        var facility = CreateFacility("CCTV", FacilityCategory.Environment, "cctv");

        // Act
        await _repository.AddAsync(facility);
        var page = await _repository.GetPagedAsync(new FacilityQueryDto());

        // Assert
        page.Items.Should().ContainSingle()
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

    [Test]
    public async Task DeleteAsync_ExistingFacility_RemovesFacilityFromDatabase()
    {
        // Arrange
        var facility = CreateFacility("Wi-Fi", FacilityCategory.Shared, "wifi");
        _context.Facilities.Add(facility);
        await _context.SaveChangesAsync();

        // Act
        await _repository.DeleteAsync(facility);

        // Assert
        var stillStored = await _context.Facilities
            .AsNoTracking()
            .AnyAsync(f => f.Id == facility.Id);
        stillStored.Should().BeFalse();
    }

    [Test]
    public async Task DeleteAsync_ExistingFacility_FreesNameForReuse()
    {
        // Arrange
        var facility = CreateFacility("Mesin Cuci", FacilityCategory.Shared, "washing-machine");
        _context.Facilities.Add(facility);
        await _context.SaveChangesAsync();

        // Act
        await _repository.DeleteAsync(facility);

        // Assert
        var exists = await _repository.FacilityNameExistsAsync("Mesin Cuci");
        exists.Should().BeFalse();
    }

    [Test]
    public async Task DeleteAsync_FacilityUsedByKostAndRoom_RemovesFacilityAssignments()
    {
        // Arrange
        var facility = CreateFacility("AC", FacilityCategory.Room, "air-vent");
        _context.Facilities.Add(facility);
        await _context.SaveChangesAsync();

        var kost = CreateKost("Kost Testing");
        var room = CreateRoom(kost.Id, "Kamar 1");
        _context.KostProperties.Add(kost);
        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        _context.KostFacilities.Add(new KostFacility { KostId = kost.Id, FacilityId = facility.Id });
        _context.RoomFacilities.Add(new RoomFacility { RoomId = room.Id, FacilityId = facility.Id });
        await _context.SaveChangesAsync();

        // Act
        await _repository.DeleteAsync(facility);

        // Assert
        var kostAssignmentExists = await _context.KostFacilities
            .AsNoTracking()
            .AnyAsync(kf => kf.FacilityId == facility.Id);
        var roomAssignmentExists = await _context.RoomFacilities
            .AsNoTracking()
            .AnyAsync(rf => rf.FacilityId == facility.Id);

        kostAssignmentExists.Should().BeFalse();
        roomAssignmentExists.Should().BeFalse();
    }

    [Test]
    public async Task DeleteAsync_FacilityUsedByKost_KeepsKostAndRoom()
    {
        // Arrange
        var facility = CreateFacility("AC", FacilityCategory.Room, "air-vent");
        _context.Facilities.Add(facility);
        await _context.SaveChangesAsync();

        var kost = CreateKost("Kost Testing");
        var room = CreateRoom(kost.Id, "Kamar 1");
        _context.KostProperties.Add(kost);
        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        _context.KostFacilities.Add(new KostFacility { KostId = kost.Id, FacilityId = facility.Id });
        await _context.SaveChangesAsync();

        // Act
        await _repository.DeleteAsync(facility);

        // Assert
        var kostExists = await _context.KostProperties.AsNoTracking().AnyAsync(k => k.Id == kost.Id);
        var roomExists = await _context.Rooms.AsNoTracking().AnyAsync(r => r.Id == room.Id);

        kostExists.Should().BeTrue();
        roomExists.Should().BeTrue();
    }

    private static KostProperty CreateKost(string name)
    {
        return new KostProperty
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = "A test kost",
            Type = KostType.Mixed,
            Address = "Jl. Testing 1",
            Latitude = -6.2m,
            Longitude = 106.8m,
            GmapsUrl = "https://maps.example.com",
            BasePriceMonthly = 1500000m,
            ContactName = "Owner",
            ContactNumber = "081234567890"
        };
    }

    private static Room CreateRoom(Guid kostId, string name)
    {
        return new Room
        {
            Id = Guid.NewGuid(),
            KostId = kostId,
            Name = name,
            AvailableRooms = 1,
            PriceMonthly = 1200000m,
            Description = "A test room"
        };
    }

    [Test]
    public async Task GetAllAsync_WhenFacilitiesExist_ReturnsAllFacilitiesOrderedByName()
    {
        // Arrange
        _context.Facilities.AddRange(
            CreateFacility("Wi-Fi", FacilityCategory.Shared, "wifi"),
            CreateFacility("AC", FacilityCategory.Room, "air-vent"),
            CreateFacility("CCTV", FacilityCategory.Environment, "cctv"));
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(3);
        result.Select(f => f.Name).Should().ContainInOrder("AC", "CCTV", "Wi-Fi");
    }

    [Test]
    public async Task GetAllAsync_WithCategoriesFilter_ReturnsOnlyMatchingCategoriesOrderedByName()
    {
        // Arrange
        _context.Facilities.AddRange(
            CreateFacility("Wi-Fi", FacilityCategory.Shared, "wifi"),
            CreateFacility("AC", FacilityCategory.Room, "air-vent"),
            CreateFacility("CCTV", FacilityCategory.Environment, "cctv"),
            CreateFacility("Jam Malam", FacilityCategory.Policy, "moon"));
        await _context.SaveChangesAsync();

        var categories = new[] { FacilityCategory.Shared, FacilityCategory.Environment };

        // Act
        var result = await _repository.GetAllAsync(categories);

        // Assert
        result.Should().HaveCount(2);
        result.Select(f => f.Name).Should().ContainInOrder("CCTV", "Wi-Fi");
    }

    [Test]
    public async Task GetAllAsync_WhenEmpty_ReturnsEmptyList()
    {
        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().BeEmpty();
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
