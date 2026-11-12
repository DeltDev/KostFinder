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

    [Test]
    public async Task ExistsByNameAsync_SameRoomExcluded_ReturnsFalse()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 1000000m);
        var room = CreateRoomEntity(kostId, "Deluxe AC", 1500000m, DateTime.UtcNow);
        await _repository.AddAsync(room, ownerId);

        // Act
        var exists = await _repository.ExistsByNameAsync(kostId, "deluxe ac", excludeRoomId: room.Id);

        // Assert
        exists.Should().BeFalse();
    }

    [Test]
    public async Task ExistsByNameAsync_DifferentRoomWithSameNameInSameKost_ReturnsTrue()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 1000000m);
        var roomA = CreateRoomEntity(kostId, "Deluxe AC", 1500000m, DateTime.UtcNow);
        var roomB = CreateRoomEntity(kostId, "Standard", 1000000m, DateTime.UtcNow);
        await _repository.AddAsync(roomA, ownerId);
        await _repository.AddAsync(roomB, ownerId);

        // Act
        var exists = await _repository.ExistsByNameAsync(kostId, "deluxe ac", excludeRoomId: roomB.Id);

        // Assert
        exists.Should().BeTrue();
    }

    [Test]
    public async Task GetByIdWithKostAsync_ExistingRoom_ReturnsRoomWithParentKost()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 1000000m);
        var room = CreateRoomEntity(kostId, "Standard", 1000000m, DateTime.UtcNow);
        await _repository.AddAsync(room, ownerId);

        // Act
        var loaded = await _repository.GetByIdWithKostAsync(room.Id);

        // Assert
        loaded.Should().NotBeNull();
        loaded!.Id.Should().Be(room.Id);
        loaded.Kost.Should().NotBeNull();
        loaded.Kost!.OwnerId.Should().Be(ownerId);
    }

    [Test]
    public async Task GetByIdWithKostAsync_NonExistentId_ReturnsNull()
    {
        // Act
        var result = await _repository.GetByIdWithKostAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    [Test]
    public async Task UpdateAvailabilityAsync_ExistingRoom_UpdatesAvailableRoomsAndUpdatedAtWithoutChangingKostBasePrice()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 0m);
        var room = CreateRoomEntity(kostId, "Standard", 1200000m, DateTime.UtcNow.AddDays(-1));
        await _repository.AddAsync(room, ownerId);
        var updatedAt = DateTime.UtcNow;

        // Act
        var updated = await _repository.UpdateAvailabilityAsync(room.Id, 0, updatedAt);

        // Assert
        updated.Should().BeTrue();
        var reloadedRoom = await _context.Rooms.AsNoTracking().SingleAsync(r => r.Id == room.Id);
        reloadedRoom.AvailableRooms.Should().Be(0);
        reloadedRoom.UpdatedAt.Should().Be(updatedAt);

        var kost = await _context.KostProperties.AsNoTracking().SingleAsync(k => k.Id == kostId);
        kost.BasePriceMonthly.Should().Be(1200000m);
    }

    [Test]
    public async Task UpdateAvailabilityAsync_NonExistentRoom_ReturnsFalse()
    {
        // Act
        var updated = await _repository.UpdateAvailabilityAsync(Guid.NewGuid(), 3, DateTime.UtcNow);

        // Assert
        updated.Should().BeFalse();
    }

    [Test]
    public async Task UpdateAsync_ValidChanges_UpdatesScalarsReplacesImagesDiffSyncsFacilitiesAndSyncsKostBasePrice()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 0m);
        var bath = new Facility { Name = "Kamar Mandi Dalam", Category = FacilityCategory.Room, IconName = "bath" };
        var ac = new Facility { Name = "AC", Category = FacilityCategory.Room, IconName = "air-vent" };
        var desk = new Facility { Name = "Meja Kerja", Category = FacilityCategory.Room, IconName = "desk" };
        _context.Facilities.AddRange(bath, ac, desk);
        await _context.SaveChangesAsync();

        var roomId = Guid.NewGuid();
        var createdAt = DateTime.UtcNow.AddDays(-1);
        await _repository.AddAsync(new Room
        {
            Id = roomId,
            KostId = kostId,
            Name = "Deluxe",
            AvailableRooms = 2,
            PriceMonthly = 1500000m,
            Length = 3.5m,
            Width = 4.0m,
            Description = "Old description",
            CreatedAt = createdAt,
            Images =
            [
                new RoomImage
                {
                    Id = Guid.NewGuid(),
                    RoomId = roomId,
                    ImagePath = "/images/Rooms/old.webp",
                    ThumbnailPath = "/images/Rooms/old-thumb.webp",
                    Caption = "Old",
                    DisplayOrder = 0
                }
            ],
            RoomFacilities =
            [
                new RoomFacility { RoomId = roomId, FacilityId = bath.Id },
                new RoomFacility { RoomId = roomId, FacilityId = ac.Id }
            ]
        }, ownerId);

        var updatedAt = DateTime.UtcNow;
        var updatedRoom = new Room
        {
            Id = roomId,
            KostId = kostId,
            Name = "Deluxe Updated",
            AvailableRooms = 5,
            PriceMonthly = 1350000m,
            Length = 4.0m,
            Width = 4.5m,
            Description = "Updated description",
            UpdatedAt = updatedAt,
            Images =
            [
                new RoomImage
                {
                    Id = Guid.NewGuid(),
                    RoomId = roomId,
                    ImagePath = "/images/Rooms/new.webp",
                    ThumbnailPath = "/images/Rooms/new-thumb.webp",
                    Caption = "New",
                    DisplayOrder = 0
                }
            ],
            RoomFacilities =
            [
                new RoomFacility { RoomId = roomId, FacilityId = ac.Id },
                new RoomFacility { RoomId = roomId, FacilityId = desk.Id }
            ]
        };

        // Act
        var updated = await _repository.UpdateAsync(updatedRoom, ownerId);

        // Assert
        updated.Should().BeTrue();
        var loaded = await _repository.GetByIdWithDetailsAsync(roomId);
        loaded.Should().NotBeNull();
        loaded!.Name.Should().Be("Deluxe Updated");
        loaded.AvailableRooms.Should().Be(5);
        loaded.PriceMonthly.Should().Be(1350000m);
        loaded.Length.Should().Be(4.0m);
        loaded.Width.Should().Be(4.5m);
        loaded.Description.Should().Be("Updated description");
        loaded.CreatedAt.Should().Be(createdAt);
        loaded.UpdatedAt.Should().Be(updatedAt);
        loaded.Images.Should().ContainSingle().Which.ImagePath.Should().Be("/images/Rooms/new.webp");
        loaded.RoomFacilities.Select(rf => rf.FacilityId).Should().BeEquivalentTo([ac.Id, desk.Id]);

        var kost = await _context.KostProperties.AsNoTracking().SingleAsync(k => k.Id == kostId);
        kost.BasePriceMonthly.Should().Be(1350000m);
        kost.UpdatedAt.Should().Be(updatedAt);
        kost.UpdatedByUserId.Should().Be(ownerId);
    }

    [Test]
    public async Task UpdateAsync_CheapestRoomPriceIncreasedWithOtherCheaperRoom_SyncsKostBasePriceToNextLowest()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 0m);
        var cheapRoom = CreateRoomEntity(kostId, "Standard", 900000m, DateTime.UtcNow.AddHours(-2));
        var midRoom = CreateRoomEntity(kostId, "Superior", 1100000m, DateTime.UtcNow.AddHours(-1));
        await _repository.AddAsync(cheapRoom, ownerId);
        await _repository.AddAsync(midRoom, ownerId);

        var updatedAt = DateTime.UtcNow;
        var updatedCheapRoom = new Room
        {
            Id = cheapRoom.Id,
            KostId = kostId,
            Name = "Standard Renovated",
            AvailableRooms = 2,
            PriceMonthly = 1400000m,
            Description = string.Empty,
            UpdatedAt = updatedAt
        };

        // Act
        await _repository.UpdateAsync(updatedCheapRoom, ownerId);

        // Assert
        var kost = await _context.KostProperties.AsNoTracking().SingleAsync(k => k.Id == kostId);
        kost.BasePriceMonthly.Should().Be(1100000m);
        kost.UpdatedAt.Should().Be(updatedAt);
    }

    [Test]
    public async Task UpdateAsync_OnlyRoomPriceIncreased_RaisesKostBasePrice()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 0m);
        var room = CreateRoomEntity(kostId, "Standard", 900000m, DateTime.UtcNow.AddHours(-1));
        await _repository.AddAsync(room, ownerId);

        var updatedAt = DateTime.UtcNow;
        var updatedRoom = new Room
        {
            Id = room.Id,
            KostId = kostId,
            Name = "Standard",
            AvailableRooms = 2,
            PriceMonthly = 1250000m,
            Description = string.Empty,
            UpdatedAt = updatedAt
        };

        // Act
        await _repository.UpdateAsync(updatedRoom, ownerId);

        // Assert
        var kost = await _context.KostProperties.AsNoTracking().SingleAsync(k => k.Id == kostId);
        kost.BasePriceMonthly.Should().Be(1250000m);
    }

    [Test]
    public async Task UpdateAsync_NonCheapestRoomPriceChanged_PreservesKostBasePriceAndUpdatedAt()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 0m);
        var firstTimestamp = DateTime.UtcNow.AddHours(-2);
        var cheapRoom = CreateRoomEntity(kostId, "Standard", 900000m, firstTimestamp);
        var expensiveRoom = CreateRoomEntity(kostId, "Deluxe", 1500000m, firstTimestamp.AddMinutes(5));
        await _repository.AddAsync(cheapRoom, ownerId);
        await _repository.AddAsync(expensiveRoom, ownerId);

        var updatedRoom = new Room
        {
            Id = expensiveRoom.Id,
            KostId = kostId,
            Name = "Deluxe",
            AvailableRooms = 1,
            PriceMonthly = 1800000m,
            Description = string.Empty,
            UpdatedAt = DateTime.UtcNow
        };

        // Act
        await _repository.UpdateAsync(updatedRoom, ownerId);

        // Assert
        var kost = await _context.KostProperties.AsNoTracking().SingleAsync(k => k.Id == kostId);
        kost.BasePriceMonthly.Should().Be(900000m);
        kost.UpdatedAt.Should().Be(firstTimestamp);
    }

    [Test]
    public async Task UpdateAsync_NonExistentRoom_ReturnsFalse()
    {
        // Act
        var updated = await _repository.UpdateAsync(
            CreateRoomEntity(Guid.NewGuid(), "Ghost", 1000000m, DateTime.UtcNow),
            Guid.NewGuid());

        // Assert
        updated.Should().BeFalse();
    }

    [Test]
    public async Task DeleteAsync_CheapestRoomWithRemainingRooms_DeletesRoomAndSyncsKostBasePriceToNextLowest()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 0m);
        var cheapRoom = CreateRoomEntity(kostId, "Standard", 900000m, DateTime.UtcNow.AddHours(-2));
        var midRoom = CreateRoomEntity(kostId, "Superior", 1200000m, DateTime.UtcNow.AddHours(-1));
        var vipRoom = CreateRoomEntity(kostId, "VIP", 1800000m, DateTime.UtcNow.AddHours(-1));
        await _repository.AddAsync(cheapRoom, ownerId);
        await _repository.AddAsync(midRoom, ownerId);
        await _repository.AddAsync(vipRoom, ownerId);

        var deletedAt = DateTime.UtcNow;

        // Act
        var deleted = await _repository.DeleteAsync(cheapRoom.Id, ownerId, deletedAt);

        // Assert
        deleted.Should().BeTrue();
        (await _context.Rooms.AnyAsync(r => r.Id == cheapRoom.Id)).Should().BeFalse();

        var kost = await _context.KostProperties.AsNoTracking().SingleAsync(k => k.Id == kostId);
        kost.BasePriceMonthly.Should().Be(1200000m);
        kost.Status.Should().Be(PublicationStatus.Published);
        kost.UpdatedAt.Should().Be(deletedAt);
        kost.UpdatedByUserId.Should().Be(ownerId);
    }

    [Test]
    public async Task DeleteAsync_MoreExpensiveRoomWithCheaperRoomRemaining_DeletesRoomAndPreservesKostBasePrice()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 0m);
        var firstTimestamp = DateTime.UtcNow.AddHours(-2);
        var cheapRoom = CreateRoomEntity(kostId, "Standard", 900000m, firstTimestamp);
        var vipRoom = CreateRoomEntity(kostId, "VIP", 1800000m, firstTimestamp.AddMinutes(5));
        await _repository.AddAsync(cheapRoom, ownerId);
        await _repository.AddAsync(vipRoom, ownerId);

        // Act
        var deleted = await _repository.DeleteAsync(vipRoom.Id, ownerId, DateTime.UtcNow);

        // Assert
        deleted.Should().BeTrue();
        var kost = await _context.KostProperties.AsNoTracking().SingleAsync(k => k.Id == kostId);
        kost.BasePriceMonthly.Should().Be(900000m);
        kost.UpdatedAt.Should().Be(firstTimestamp);
    }

    [Test]
    public async Task DeleteAsync_LastRoomOnPublishedKost_ResetsKostBasePriceToZeroAndRevertsStatusToDraft()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 0m, status: PublicationStatus.Published);
        var room = CreateRoomEntity(kostId, "Standard", 1200000m, DateTime.UtcNow.AddHours(-1));
        await _repository.AddAsync(room, ownerId);
        var deletedAt = DateTime.UtcNow;

        // Act
        var deleted = await _repository.DeleteAsync(room.Id, ownerId, deletedAt);

        // Assert
        deleted.Should().BeTrue();
        (await _context.Rooms.AnyAsync(r => r.KostId == kostId)).Should().BeFalse();

        var kost = await _context.KostProperties.AsNoTracking().SingleAsync(k => k.Id == kostId);
        kost.BasePriceMonthly.Should().Be(0m);
        kost.Status.Should().Be(PublicationStatus.Draft);
        kost.UpdatedAt.Should().Be(deletedAt);
        kost.UpdatedByUserId.Should().Be(ownerId);
    }

    [Test]
    public async Task DeleteAsync_LastRoomOnArchivedKost_ResetsKostBasePriceToZeroAndPreservesArchivedStatus()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 0m, status: PublicationStatus.Archived);
        var room = CreateRoomEntity(kostId, "Standard", 1200000m, DateTime.UtcNow.AddHours(-1));
        await _repository.AddAsync(room, ownerId);
        var deletedAt = DateTime.UtcNow;

        // Act
        var deleted = await _repository.DeleteAsync(room.Id, ownerId, deletedAt);

        // Assert
        deleted.Should().BeTrue();
        var kost = await _context.KostProperties.AsNoTracking().SingleAsync(k => k.Id == kostId);
        kost.BasePriceMonthly.Should().Be(0m);
        kost.Status.Should().Be(PublicationStatus.Archived);
        kost.UpdatedAt.Should().Be(deletedAt);
    }

    [Test]
    public async Task DeleteAsync_RoomWithImagesAndFacilities_SetsDeletedAtAndPreservesRowAndRelations()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 0m);
        var ac = new Facility { Name = "AC", Category = FacilityCategory.Room, IconName = "air-vent" };
        _context.Facilities.Add(ac);
        await _context.SaveChangesAsync();

        var roomId = Guid.NewGuid();
        await _repository.AddAsync(new Room
        {
            Id = roomId,
            KostId = kostId,
            Name = "Deluxe",
            AvailableRooms = 1,
            PriceMonthly = 1500000m,
            CreatedAt = DateTime.UtcNow,
            Images =
            [
                new RoomImage
                {
                    Id = Guid.NewGuid(),
                    RoomId = roomId,
                    ImagePath = "/images/Rooms/bed.webp",
                    ThumbnailPath = "/images/Rooms/bed-thumb.webp",
                    Caption = "Bed",
                    DisplayOrder = 0
                }
            ],
            RoomFacilities = [new RoomFacility { RoomId = roomId, FacilityId = ac.Id }]
        }, ownerId);

        var deletedAt = DateTime.UtcNow;

        // Act
        var deleted = await _repository.DeleteAsync(roomId, ownerId, deletedAt);

        // Assert
        deleted.Should().BeTrue();
        (await _context.Rooms.AnyAsync(r => r.Id == roomId)).Should().BeFalse();
        (await _context.RoomImages.AnyAsync(i => i.RoomId == roomId)).Should().BeFalse();
        (await _context.RoomFacilities.AnyAsync(rf => rf.RoomId == roomId)).Should().BeFalse();

        var persisted = await _context.Rooms
            .IgnoreQueryFilters()
            .Include(r => r.Images)
            .Include(r => r.RoomFacilities)
            .AsNoTracking()
            .SingleAsync(r => r.Id == roomId);

        persisted.DeletedAt.Should().Be(deletedAt);
        persisted.UpdatedAt.Should().Be(deletedAt);
        persisted.Images.Should().ContainSingle();
        persisted.RoomFacilities.Should().ContainSingle();
    }

    [Test]
    public async Task QueriesAndMutations_SoftDeletedRoom_ExcludesRoomFromReadsUpdatesAndNameChecks()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 0m);
        var room = CreateRoomEntity(kostId, "Deluxe", 1500000m, DateTime.UtcNow.AddHours(-1));
        await _repository.AddAsync(room, ownerId);

        var deleted = await _repository.DeleteAsync(room.Id, ownerId, DateTime.UtcNow);
        deleted.Should().BeTrue();
        _context.ChangeTracker.Clear();

        var updatedRoom = CreateRoomEntity(kostId, "Deluxe", 1600000m, DateTime.UtcNow);
        updatedRoom.Id = room.Id;

        // Act & Assert
        (await _repository.GetByIdWithKostAsync(room.Id)).Should().BeNull();
        (await _repository.GetByIdWithDetailsAsync(room.Id)).Should().BeNull();
        (await _repository.ExistsByNameAsync(kostId, "Deluxe")).Should().BeFalse();
        (await _repository.UpdateAvailabilityAsync(room.Id, 0, DateTime.UtcNow)).Should().BeFalse();
        (await _repository.UpdateAsync(updatedRoom, ownerId)).Should().BeFalse();
        (await _repository.DeleteAsync(room.Id, ownerId, DateTime.UtcNow)).Should().BeFalse();
    }

    [Test]
    public async Task DeleteAsync_NonExistentRoom_ReturnsFalse()
    {
        // Act
        var deleted = await _repository.DeleteAsync(Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow);

        // Assert
        deleted.Should().BeFalse();
    }

    [Test]
    public async Task QueriesAndMutations_SoftDeletedParentKost_ExcludesRoomFromReadsAndMutations()
    {
        // Arrange
        var (ownerId, kostId) = await SeedOwnerAndKostAsync(initialBasePrice: 0m);
        var room = CreateRoomEntity(kostId, "Deluxe", 1500000m, DateTime.UtcNow.AddHours(-1));
        await _repository.AddAsync(room, ownerId);

        var kost = await _context.KostProperties.SingleAsync(k => k.Id == kostId);
        kost.DeletedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        var updatedRoom = CreateRoomEntity(kostId, "Deluxe", 1600000m, DateTime.UtcNow);
        updatedRoom.Id = room.Id;

        // Act & Assert
        (await _repository.GetByIdWithKostAsync(room.Id)).Should().BeNull();
        (await _repository.GetByIdWithDetailsAsync(room.Id)).Should().BeNull();
        (await _repository.ExistsByNameAsync(kostId, "Deluxe")).Should().BeFalse();
        (await _repository.UpdateAvailabilityAsync(room.Id, 0, DateTime.UtcNow)).Should().BeFalse();
        (await _repository.UpdateAsync(updatedRoom, ownerId)).Should().BeFalse();
        (await _repository.DeleteAsync(room.Id, ownerId, DateTime.UtcNow)).Should().BeFalse();
    }

    private async Task<(Guid OwnerId, Guid KostId)> SeedOwnerAndKostAsync(
        decimal initialBasePrice,
        string emailSuffix = "a",
        PublicationStatus status = PublicationStatus.Published)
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
            Status = status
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
