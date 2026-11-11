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
public class KostRepositoryTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private KostRepository _repository = null!;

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

        _repository = new KostRepository(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    [Test]
    public async Task AddAsync_ValidKostWithRelations_PersistsAllRelatedEntitiesAtomically()
    {
        // Arrange
        var owner = new ApplicationUser { Id = Guid.NewGuid(), Email = "owner@test.com", FullName = "Owner" };
        var office = new Office
        {
            Id = Guid.NewGuid(),
            Name = "PT. Formulatrix Indonesia Salatiga",
            Address = "Jl. Soekarno Hatta No.121",
            City = "Salatiga",
            Latitude = -7.366327m,
            Longitude = 110.514347m,
            IsActive = true
        };
        var facility = new Facility { Name = "Wi-Fi", Category = FacilityCategory.Shared, IconName = "wifi" };

        _context.Users.Add(owner);
        _context.Offices.Add(office);
        _context.Facilities.Add(facility);
        await _context.SaveChangesAsync();

        var kostId = Guid.NewGuid();
        var kost = new KostProperty
        {
            Id = kostId,
            OwnerId = owner.Id,
            CreatedByUserId = owner.Id,
            Name = "Kost Anggrek",
            Description = "Dekat kantor",
            Type = KostType.Female,
            Address = "Jl. Anggrek No. 1",
            Latitude = -7.360000m,
            Longitude = 110.510000m,
            GmapsUrl = string.Empty,
            BasePriceMonthly = 1250000m,
            ContactName = "Bu Ani",
            ContactNumber = "6281234567890",
            Status = PublicationStatus.Published,
            Images =
            [
                new KostImage
                {
                    Id = Guid.NewGuid(),
                    KostId = kostId,
                    ImagePath = "/images/Kosts/second.webp",
                    ThumbnailPath = "/images/Kosts/second-thumb.webp",
                    Caption = "Second",
                    DisplayOrder = 1
                },
                new KostImage
                {
                    Id = Guid.NewGuid(),
                    KostId = kostId,
                    ImagePath = "/images/Kosts/first.webp",
                    ThumbnailPath = "/images/Kosts/first-thumb.webp",
                    Caption = "First",
                    DisplayOrder = 0
                }
            ],
            KostFacilities =
            [
                new KostFacility { KostId = kostId, FacilityId = facility.Id }
            ],
            KostOfficeDistances =
            [
                new KostOfficeDistance
                {
                    KostId = kostId,
                    OfficeId = office.Id,
                    DistanceMeters = 850,
                    UpdatedAt = DateTime.UtcNow
                }
            ]
        };

        // Act
        await _repository.AddAsync(kost);
        var loaded = await _repository.GetByIdWithDetailsAsync(kostId);

        // Assert
        loaded.Should().NotBeNull();
        loaded!.Name.Should().Be("Kost Anggrek");
        loaded.Images.Should().HaveCount(2);
        loaded.Images.Select(i => i.DisplayOrder).Should().ContainInOrder(0, 1);
        loaded.KostFacilities.Should().ContainSingle()
            .Which.Facility!.Name.Should().Be("Wi-Fi");
        loaded.KostOfficeDistances.Should().ContainSingle()
            .Which.Office!.Name.Should().Be("PT. Formulatrix Indonesia Salatiga");
    }

    [Test]
    public async Task GetByIdAsync_ExistingId_ReturnsKost()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var kost = new KostProperty
        {
            Id = kostId,
            Name = "Kost Melati",
            Description = string.Empty,
            Type = KostType.Female,
            Address = "Jl. Melati No. 5",
            Latitude = -7.360000m,
            Longitude = 110.510000m,
            GmapsUrl = string.Empty,
            BasePriceMonthly = 900000m,
            ContactName = "Bu Melati",
            ContactNumber = "6281234567890",
            Status = PublicationStatus.Published
        };

        await _repository.AddAsync(kost);

        // Act
        var result = await _repository.GetByIdAsync(kostId);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(kostId);
        result.Name.Should().Be("Kost Melati");
    }

    [Test]
    public async Task GetByIdAsync_NonExistentId_ReturnsNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    [Test]
    public async Task GetByIdWithDetailsAsync_ExistingKostWithRoomsAndRelations_LoadsCompleteGraph()
    {
        // Arrange
        var office = new Office
        {
            Id = Guid.NewGuid(),
            Name = "PT. Formulatrix Indonesia Salatiga",
            Address = "Jl. Soekarno Hatta No.121",
            City = "Salatiga",
            Latitude = -7.366327m,
            Longitude = 110.514347m,
            IsActive = true
        };
        var sharedFacility = new Facility { Name = "Wi-Fi", Category = FacilityCategory.Shared, IconName = "wifi" };
        var roomFacility = new Facility { Name = "AC", Category = FacilityCategory.Room, IconName = "air-vent" };

        _context.Offices.Add(office);
        _context.Facilities.AddRange(sharedFacility, roomFacility);
        await _context.SaveChangesAsync();

        var kostId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var kost = new KostProperty
        {
            Id = kostId,
            Name = "Kost Kenanga",
            Description = "Lengkap dengan kamar AC",
            Type = KostType.Mixed,
            Address = "Jl. Kenanga No. 8",
            Latitude = -7.360000m,
            Longitude = 110.510000m,
            GmapsUrl = string.Empty,
            BasePriceMonthly = 1200000m,
            ContactName = "Pak Budi",
            ContactNumber = "6281234567890",
            Status = PublicationStatus.Published,
            KostFacilities = [new KostFacility { KostId = kostId, FacilityId = sharedFacility.Id }],
            KostOfficeDistances =
            [
                new KostOfficeDistance
                {
                    KostId = kostId,
                    OfficeId = office.Id,
                    DistanceMeters = 600,
                    UpdatedAt = DateTime.UtcNow
                }
            ],
            Rooms =
            [
                new Room
                {
                    Id = roomId,
                    KostId = kostId,
                    Name = "Deluxe AC",
                    AvailableRooms = 2,
                    PriceMonthly = 1200000m,
                    Length = 3.5m,
                    Width = 4.0m,
                    Description = "Kamar luas",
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
                    RoomFacilities = [new RoomFacility { RoomId = roomId, FacilityId = roomFacility.Id }]
                }
            ]
        };

        await _repository.AddAsync(kost);

        // Act
        var loaded = await _repository.GetByIdWithDetailsAsync(kostId);

        // Assert
        loaded.Should().NotBeNull();
        loaded!.Rooms.Should().ContainSingle();
        var loadedRoom = loaded.Rooms.Single();
        loadedRoom.Name.Should().Be("Deluxe AC");
        loadedRoom.Images.Select(i => i.DisplayOrder).Should().ContainInOrder(0, 1);
        loadedRoom.RoomFacilities.Should().ContainSingle()
            .Which.Facility!.Name.Should().Be("AC");
    }

    [Test]
    public async Task GetByIdWithDetailsAsync_KostWithInactiveOfficeDistance_ExcludesInactiveOffice()
    {
        // Arrange
        var activeOffice = new Office
        {
            Id = Guid.NewGuid(),
            Name = "Active Office",
            Address = "Jl. Aktif No. 1",
            City = "Salatiga",
            Latitude = -7.366327m,
            Longitude = 110.514347m,
            IsActive = true
        };
        var inactiveOffice = new Office
        {
            Id = Guid.NewGuid(),
            Name = "Closed Office",
            Address = "Jl. Tutup No. 2",
            City = "Salatiga",
            Latitude = -7.370000m,
            Longitude = 110.520000m,
            IsActive = false
        };

        _context.Offices.AddRange(activeOffice, inactiveOffice);
        await _context.SaveChangesAsync();

        var kostId = Guid.NewGuid();
        var kost = new KostProperty
        {
            Id = kostId,
            Name = "Kost Cempaka",
            Description = string.Empty,
            Type = KostType.Female,
            Address = "Jl. Cempaka No. 10",
            Latitude = -7.360000m,
            Longitude = 110.510000m,
            GmapsUrl = string.Empty,
            BasePriceMonthly = 1000000m,
            ContactName = "Bu Sari",
            ContactNumber = "6281234567890",
            Status = PublicationStatus.Published,
            KostOfficeDistances =
            [
                new KostOfficeDistance { KostId = kostId, OfficeId = activeOffice.Id, DistanceMeters = 500 },
                new KostOfficeDistance { KostId = kostId, OfficeId = inactiveOffice.Id, DistanceMeters = 300 }
            ]
        };

        await _repository.AddAsync(kost);

        // Act
        var loaded = await _repository.GetByIdWithDetailsAsync(kostId);

        // Assert
        loaded.Should().NotBeNull();
        loaded!.KostOfficeDistances.Should().ContainSingle()
            .Which.OfficeId.Should().Be(activeOffice.Id);
    }

    [Test]
    public async Task GetByIdWithDetailsAsync_NonExistentId_ReturnsNull()
    {
        // Act
        var result = await _repository.GetByIdWithDetailsAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }
}
