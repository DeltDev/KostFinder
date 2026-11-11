using FluentAssertions;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Models;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Tests.Infrastructure.Repositories;

[TestFixture]
public class RoomRepositoryTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private RoomRepository _repository = null!;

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

        _repository = new RoomRepository(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    [Test]
    public async Task AddAsync_FirstRoomHigherThanInitialBasePrice_SyncsKostBasePriceToRoomPrice()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 1000000m);
        var createdAt = DateTime.UtcNow;
        var room = CreateRoomEntity(kostId, "Deluxe", 1500000m, createdAt);

        // Act
        await _repository.AddAsync(room, ownerId);

        // Assert
        var updatedKost = await _context.KostProperties.AsNoTracking().SingleAsync(k => k.Id == kostId);
        updatedKost.BasePriceMonthly.Should().Be(1500000m);
        updatedKost.UpdatedAt.Should().Be(createdAt);
        updatedKost.UpdatedByUserId.Should().Be(ownerId);
    }

    [Test]
    public async Task AddAsync_FirstRoomLowerThanInitialBasePrice_SyncsKostBasePriceToRoomPrice()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 1500000m);
        var room = CreateRoomEntity(kostId, "Standard", 950000m, DateTime.UtcNow);

        // Act
        await _repository.AddAsync(room, ownerId);

        // Assert
        var updatedKost = await _context.KostProperties.AsNoTracking().SingleAsync(k => k.Id == kostId);
        updatedKost.BasePriceMonthly.Should().Be(950000m);
    }

    [Test]
    public async Task AddAsync_CheaperSecondRoom_LowersKostBasePriceToNewMinimum()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 1000000m);
        await _repository.AddAsync(CreateRoomEntity(kostId, "Deluxe", 1500000m, DateTime.UtcNow), ownerId);

        var cheaperTimestamp = DateTime.UtcNow.AddMinutes(1);
        var cheaperRoom = CreateRoomEntity(kostId, "Economy", 1100000m, cheaperTimestamp);

        // Act
        await _repository.AddAsync(cheaperRoom, ownerId);

        // Assert
        var updatedKost = await _context.KostProperties.AsNoTracking().SingleAsync(k => k.Id == kostId);
        updatedKost.BasePriceMonthly.Should().Be(1100000m);
        updatedKost.UpdatedAt.Should().Be(cheaperTimestamp);
    }

    [Test]
    public async Task AddAsync_MoreExpensiveSecondRoom_PreservesLowerKostBasePrice()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 1000000m);
        var firstTimestamp = DateTime.UtcNow;
        await _repository.AddAsync(CreateRoomEntity(kostId, "Standard", 1200000m, firstTimestamp), ownerId);

        var expensiveRoom = CreateRoomEntity(kostId, "Suite", 2000000m, firstTimestamp.AddMinutes(5));

        // Act
        await _repository.AddAsync(expensiveRoom, ownerId);

        // Assert
        var updatedKost = await _context.KostProperties.AsNoTracking().SingleAsync(k => k.Id == kostId);
        updatedKost.BasePriceMonthly.Should().Be(1200000m);
        updatedKost.UpdatedAt.Should().Be(firstTimestamp);
    }

    [Test]
    public async Task AddAsync_FirstRoomEqualsInitialBasePrice_LeavesKostUpdatedAtUnchanged()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 1200000m);
        var room = CreateRoomEntity(kostId, "Standard", 1200000m, DateTime.UtcNow);

        // Act
        await _repository.AddAsync(room, ownerId);

        // Assert
        var kost = await _context.KostProperties.AsNoTracking().SingleAsync(k => k.Id == kostId);
        kost.BasePriceMonthly.Should().Be(1200000m);
        kost.UpdatedAt.Should().BeNull();
        kost.UpdatedByUserId.Should().BeNull();
    }

    [Test]
    public async Task AddAsync_RoomWithImagesAndFacilities_PersistsRelationsAndLoadsOrderedDetails()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 1000000m);
        var facility = new Facility { Name = "AC", Category = FacilityCategory.Room, IconName = "air-vent" };
        _context.Facilities.Add(facility);
        await _context.SaveChangesAsync();

        var roomId = Guid.NewGuid();
        var room = new Room
        {
            Id = roomId,
            KostId = kostId,
            Name = "Deluxe",
            AvailableRooms = 2,
            PriceMonthly = 1400000m,
            Length = 3.50m,
            Width = 4.00m,
            Description = "Ber-AC",
            CreatedAt = DateTime.UtcNow,
            Images =
            [
                new RoomImage
                {
                    Id = Guid.NewGuid(),
                    RoomId = roomId,
                    ImagePath = "/images/Rooms/second.webp",
                    ThumbnailPath = "/images/Rooms/second-thumb.webp",
                    Caption = "Second",
                    DisplayOrder = 1
                },
                new RoomImage
                {
                    Id = Guid.NewGuid(),
                    RoomId = roomId,
                    ImagePath = "/images/Rooms/first.webp",
                    ThumbnailPath = "/images/Rooms/first-thumb.webp",
                    Caption = "First",
                    DisplayOrder = 0
                }
            ],
            RoomFacilities =
            [
                new RoomFacility { RoomId = roomId, FacilityId = facility.Id }
            ]
        };

        // Act
        await _repository.AddAsync(room, ownerId);
        var loaded = await _repository.GetByIdWithDetailsAsync(roomId);

        // Assert
        loaded.Should().NotBeNull();
        loaded!.Name.Should().Be("Deluxe");
        loaded.Kost.Should().NotBeNull();
        loaded.Kost!.Id.Should().Be(kostId);
        loaded.Kost.OwnerId.Should().Be(ownerId);
        loaded.Kost.Status.Should().Be(PublicationStatus.Published);
        loaded.Images.Should().HaveCount(2);
        loaded.Images.Select(i => i.DisplayOrder).Should().ContainInOrder(0, 1);
        loaded.RoomFacilities.Should().ContainSingle()
            .Which.Facility!.Name.Should().Be("AC");
    }

    [Test]
    public async Task ExistsByNameAsync_MatchingNameDifferentCaseInSameKost_ReturnsTrue()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 1000000m);
        await _repository.AddAsync(CreateRoomEntity(kostId, "Deluxe AC", 1500000m, DateTime.UtcNow), ownerId);

        // Act
        var exists = await _repository.ExistsByNameAsync(kostId, "  deluxe ac ");

        // Assert
        exists.Should().BeTrue();
    }

    [Test]
    public async Task ExistsByNameAsync_NonMatchingNameInSameKost_ReturnsFalse()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 1000000m);
        await _repository.AddAsync(CreateRoomEntity(kostId, "Deluxe AC", 1500000m, DateTime.UtcNow), ownerId);

        // Act
        var exists = await _repository.ExistsByNameAsync(kostId, "Standard");

        // Assert
        exists.Should().BeFalse();
    }

    [Test]
    public async Task ExistsByNameAsync_SameNameInDifferentKost_ReturnsFalse()
    {
        // Arrange
        var (ownerId, kostIdA) = await SeedOwnerAndKostAsync(initialBasePrice: 1000000m);
        var (_, kostIdB) = await SeedOwnerAndKostAsync(initialBasePrice: 1000000m, emailSuffix: "b");
        await _repository.AddAsync(CreateRoomEntity(kostIdA, "Deluxe AC", 1500000m, DateTime.UtcNow), ownerId);

        // Act
        var exists = await _repository.ExistsByNameAsync(kostIdB, "Deluxe AC");

        // Assert
        exists.Should().BeFalse();
    }

    [Test]
    public async Task GetByIdWithDetailsAsync_NonExistentId_ReturnsNull()
    {
        // Act
        var result = await _repository.GetByIdWithDetailsAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    private async Task<(Guid OwnerId, Guid KostId)> SeedOwnerAndKostAsync(
        decimal initialBasePrice,
        string emailSuffix = "a")
    {
        var owner = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = $"owner-{emailSuffix}@test.com",
            FullName = "Owner"
        };
        var kost = new KostProperty
        {
            Id = Guid.NewGuid(),
            OwnerId = owner.Id,
            CreatedByUserId = owner.Id,
            Name = $"Kost {emailSuffix}",
            Description = string.Empty,
            Type = KostType.Mixed,
            Address = "Jl. Soekarno Hatta",
            Latitude = -7.36m,
            Longitude = 110.51m,
            GmapsUrl = string.Empty,
            BasePriceMonthly = initialBasePrice,
            ContactName = "Owner",
            ContactNumber = "6281234567890",
            Status = PublicationStatus.Published
        };

        _context.Users.Add(owner);
        _context.KostProperties.Add(kost);
        await _context.SaveChangesAsync();

        return (owner.Id, kost.Id);
    }

    private static Room CreateRoomEntity(Guid kostId, string name, decimal priceMonthly, DateTime createdAt)
    {
        return new Room
        {
            Id = Guid.NewGuid(),
            KostId = kostId,
            Name = name,
            AvailableRooms = 2,
            PriceMonthly = priceMonthly,
            Description = string.Empty,
            CreatedAt = createdAt
        };
    }
}
