using FluentAssertions;
using KostFinder.Application.DTOs.Kosts;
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

    [Test]
    public async Task GetPagedAsync_PublishedAndNonPublishedKosts_ReturnsOnlyPublishedKosts()
    {
        // Arrange
        await SeedCatalogSampleDataAsync();

        // Act
        var result = await _repository.GetPagedAsync(new KostFilterQueryDto());

        // Assert
        result.TotalCount.Should().Be(3);
        result.Items.Select(i => i.Name)
            .Should().BeEquivalentTo(["Kost Anggrek", "Kost Mawar", "Kost Melati"]);
        result.Items.Should().NotContain(i => i.Name.Contains("Draft") || i.Name.Contains("Archived"));
    }

    [Test]
    public async Task GetPagedAsync_SearchTermAndTypeProvided_FiltersByNameOrAddressAndKostType()
    {
        // Arrange
        await SeedCatalogSampleDataAsync();

        // Act
        var byAddress = await _repository.GetPagedAsync(new KostFilterQueryDto
        {
            SearchTerm = "soekarno",
            Type = KostType.Female
        });

        // Assert
        byAddress.TotalCount.Should().Be(1);
        byAddress.Items.Single().Name.Should().Be("Kost Mawar");
    }

    [Test]
    public async Task GetPagedAsync_PriceRangeWithDifferentDigitCounts_FiltersAndSortsNumericallyOnSqlite()
    {
        // Arrange
        await SeedCatalogSampleDataAsync();

        // Act
        var filtered = await _repository.GetPagedAsync(new KostFilterQueryDto
        {
            MinPrice = 900000m,
            MaxPrice = 1500000m,
            SortBy = "price_asc"
        });

        // Assert (900000 < 1500000 numerically even though "900000" > "1500000" lexicographically)
        filtered.TotalCount.Should().Be(2);
        filtered.Items.Select(i => i.Name).Should().ContainInOrder("Kost Melati", "Kost Mawar");
        filtered.Items.Select(i => i.BasePriceMonthly).Should().ContainInOrder(900000m, 1500000m);

        var descending = await _repository.GetPagedAsync(new KostFilterQueryDto
        {
            SortBy = "price_desc"
        });
        descending.Items.Select(i => i.BasePriceMonthly).Should().ContainInOrder(2500000m, 1500000m, 900000m);
    }

    [Test]
    public async Task GetPagedAsync_FacilityIdsAcrossKostAndRoomFacilities_RequiresAllFacilities()
    {
        // Arrange
        var seeded = await SeedCatalogSampleDataAsync();

        // Act: AC (Room) + Wi-Fi (Shared)
        var result = await _repository.GetPagedAsync(new KostFilterQueryDto
        {
            FacilityIds = $"{seeded.AcId},{seeded.WifiId}"
        });

        // Assert: Kost Mawar (has Wi-Fi + Room AC) and Kost Anggrek (has Wi-Fi + Room AC) match; Kost Melati (Wi-Fi only) does not
        result.TotalCount.Should().Be(2);
        result.Items.Select(i => i.Name).Should().BeEquivalentTo(["Kost Mawar", "Kost Anggrek"]);
    }

    [Test]
    public async Task GetPagedAsync_MaxDistanceAndOptionalOfficeId_FiltersAndSelectsTargetOfficeDistance()
    {
        // Arrange
        var seeded = await SeedCatalogSampleDataAsync();

        // Act: Nearest active office within 2 km (ignores inactive 100m office)
        var nearestWithin2Km = await _repository.GetPagedAsync(new KostFilterQueryDto
        {
            MaxDistanceKm = 2,
            SortBy = "distance_asc"
        });

        // Assert
        nearestWithin2Km.TotalCount.Should().Be(2);
        nearestWithin2Km.Items.Select(i => i.Name).Should().ContainInOrder("Kost Melati", "Kost Mawar");
        nearestWithin2Km.Items[0].OfficeName.Should().Be("Salatiga Main");
        nearestWithin2Km.Items[0].DistanceToOfficeMeters.Should().Be(600);

        // Act: Explicit Semarang office filter within 3 km
        var semarangWithin3Km = await _repository.GetPagedAsync(new KostFilterQueryDto
        {
            OfficeId = seeded.SemarangOfficeId,
            MaxDistanceKm = 3
        });

        // Assert
        semarangWithin3Km.TotalCount.Should().Be(1);
        var semarangItem = semarangWithin3Km.Items.Single();
        semarangItem.Name.Should().Be("Kost Anggrek");
        semarangItem.OfficeId.Should().Be(seeded.SemarangOfficeId);
        semarangItem.OfficeName.Should().Be("Semarang Branch");
        semarangItem.DistanceToOfficeMeters.Should().Be(2500);
    }

    [Test]
    public async Task GetPagedAsync_AvailableOnlyAndSummaryProjection_ComputesThumbnailAndAvailability()
    {
        // Arrange
        await SeedCatalogSampleDataAsync();

        // Act
        var availableOnly = await _repository.GetPagedAsync(new KostFilterQueryDto
        {
            AvailableOnly = true,
            SortBy = "newest"
        });

        // Assert
        availableOnly.TotalCount.Should().Be(2);
        availableOnly.Items.Select(i => i.Name).Should().ContainInOrder("Kost Anggrek", "Kost Mawar");

        var mawar = availableOnly.Items.Single(i => i.Name == "Kost Mawar");
        mawar.PrimaryThumbnailUrl.Should().Be("/images/Kosts/mawar-1-thumb.webp");
        mawar.AvailableRooms.Should().Be(3);
        mawar.IsAvailable.Should().BeTrue();

        // Also verify full kost projection when AvailableOnly is null
        var all = await _repository.GetPagedAsync(new KostFilterQueryDto());
        var melati = all.Items.Single(i => i.Name == "Kost Melati");
        melati.PrimaryThumbnailUrl.Should().Be(string.Empty);
        melati.AvailableRooms.Should().Be(0);
        melati.IsAvailable.Should().BeFalse();
    }

    [Test]
    public async Task GetPagedAsync_PaginationRequested_ReturnsAccuratePageSliceAndMetadata()
    {
        // Arrange
        await SeedCatalogSampleDataAsync();

        // Act
        var page2 = await _repository.GetPagedAsync(new KostFilterQueryDto
        {
            SortBy = "price_asc",
            PageNumber = 2,
            PageSize = 2
        });

        // Assert
        page2.PageNumber.Should().Be(2);
        page2.PageSize.Should().Be(2);
        page2.TotalCount.Should().Be(3);
        page2.TotalPages.Should().Be(2);
        page2.HasPreviousPage.Should().BeTrue();
        page2.HasNextPage.Should().BeFalse();
        page2.Items.Should().ContainSingle().Which.Name.Should().Be("Kost Anggrek");
    }

    private async Task<(int AcId, int WifiId, Guid SalatigaOfficeId, Guid SemarangOfficeId)> SeedCatalogSampleDataAsync()
    {
        var salatigaOffice = new Office
        {
            Id = Guid.NewGuid(),
            Name = "Salatiga Main",
            Address = "Jl. Soekarno Hatta No.121",
            City = "Salatiga",
            Latitude = -7.366327m,
            Longitude = 110.514347m,
            IsActive = true
        };
        var semarangOffice = new Office
        {
            Id = Guid.NewGuid(),
            Name = "Semarang Branch",
            Address = "Jl. Tugu Wijaya III No.5",
            City = "Semarang",
            Latitude = -6.965279m,
            Longitude = 110.332662m,
            IsActive = true
        };
        var inactiveOffice = new Office
        {
            Id = Guid.NewGuid(),
            Name = "Closed Office",
            Address = "Jl. Lama",
            City = "Salatiga",
            Latitude = -7.360000m,
            Longitude = 110.510000m,
            IsActive = false
        };

        var ac = new Facility { Name = "AC", Category = FacilityCategory.Room, IconName = "air-vent" };
        var wifi = new Facility { Name = "Wi-Fi", Category = FacilityCategory.Shared, IconName = "wifi" };

        _context.Offices.AddRange(salatigaOffice, semarangOffice, inactiveOffice);
        _context.Facilities.AddRange(ac, wifi);
        await _context.SaveChangesAsync();

        var now = DateTime.UtcNow;

        // 1. Kost Melati (Published, Female, 900k, 600m to Salatiga, Wi-Fi only, 0 available rooms)
        var melatiId = Guid.NewGuid();
        await _repository.AddAsync(new KostProperty
        {
            Id = melatiId,
            Name = "Kost Melati",
            Description = "Tenang",
            Type = KostType.Female,
            Address = "Jl. Melati No. 1, Salatiga",
            Latitude = -7.361000m,
            Longitude = 110.511000m,
            BasePriceMonthly = 900000m,
            ContactName = "Bu Melati",
            ContactNumber = "6281234567801",
            Status = PublicationStatus.Published,
            CreatedAt = now.AddDays(-3),
            KostFacilities = [new KostFacility { KostId = melatiId, FacilityId = wifi.Id }],
            KostOfficeDistances =
            [
                new KostOfficeDistance { KostId = melatiId, OfficeId = salatigaOffice.Id, DistanceMeters = 600 },
                new KostOfficeDistance { KostId = melatiId, OfficeId = semarangOffice.Id, DistanceMeters = 45000 }
            ],
            Rooms =
            [
                new Room
                {
                    Id = Guid.NewGuid(),
                    KostId = melatiId,
                    Name = "Standard",
                    AvailableRooms = 0,
                    PriceMonthly = 900000m,
                    CreatedAt = now.AddDays(-3)
                }
            ]
        });

        // 2. Kost Mawar (Published, Female, 1.5M, 1500m to Salatiga, Wi-Fi + Room AC, 3 available rooms)
        var mawarId = Guid.NewGuid();
        var mawarRoomId = Guid.NewGuid();
        await _repository.AddAsync(new KostProperty
        {
            Id = mawarId,
            Name = "Kost Mawar",
            Description = "Nyaman",
            Type = KostType.Female,
            Address = "Jl. Soekarno Hatta No. 10, Salatiga",
            Latitude = -7.365000m,
            Longitude = 110.515000m,
            BasePriceMonthly = 1500000m,
            ContactName = "Bu Mawar",
            ContactNumber = "6281234567802",
            Status = PublicationStatus.Published,
            CreatedAt = now.AddDays(-2),
            Images =
            [
                new KostImage
                {
                    Id = Guid.NewGuid(),
                    KostId = mawarId,
                    ImagePath = "/images/Kosts/mawar-2.webp",
                    ThumbnailPath = "/images/Kosts/mawar-2-thumb.webp",
                    DisplayOrder = 1
                },
                new KostImage
                {
                    Id = Guid.NewGuid(),
                    KostId = mawarId,
                    ImagePath = "/images/Kosts/mawar-1.webp",
                    ThumbnailPath = "/images/Kosts/mawar-1-thumb.webp",
                    DisplayOrder = 0
                }
            ],
            KostFacilities = [new KostFacility { KostId = mawarId, FacilityId = wifi.Id }],
            KostOfficeDistances =
            [
                new KostOfficeDistance { KostId = mawarId, OfficeId = salatigaOffice.Id, DistanceMeters = 1500 },
                new KostOfficeDistance { KostId = mawarId, OfficeId = semarangOffice.Id, DistanceMeters = 44000 }
            ],
            Rooms =
            [
                new Room
                {
                    Id = mawarRoomId,
                    KostId = mawarId,
                    Name = "Deluxe AC",
                    AvailableRooms = 3,
                    PriceMonthly = 1500000m,
                    CreatedAt = now.AddDays(-2),
                    RoomFacilities = [new RoomFacility { RoomId = mawarRoomId, FacilityId = ac.Id }]
                }
            ]
        });

        // 3. Kost Anggrek (Published, Male, 2.5M, 2500m to Semarang, 100m to inactiveOffice, Wi-Fi + Room AC, 2 available rooms)
        var anggrekId = Guid.NewGuid();
        var anggrekRoomId = Guid.NewGuid();
        await _repository.AddAsync(new KostProperty
        {
            Id = anggrekId,
            Name = "Kost Anggrek",
            Description = "Eksklusif",
            Type = KostType.Male,
            Address = "Jl. Tugu Wijaya No. 8, Semarang",
            Latitude = -6.968000m,
            Longitude = 110.335000m,
            BasePriceMonthly = 2500000m,
            ContactName = "Pak Anggrek",
            ContactNumber = "6281234567803",
            Status = PublicationStatus.Published,
            CreatedAt = now.AddDays(-1),
            KostFacilities = [new KostFacility { KostId = anggrekId, FacilityId = wifi.Id }],
            KostOfficeDistances =
            [
                new KostOfficeDistance { KostId = anggrekId, OfficeId = salatigaOffice.Id, DistanceMeters = 46000 },
                new KostOfficeDistance { KostId = anggrekId, OfficeId = semarangOffice.Id, DistanceMeters = 2500 },
                new KostOfficeDistance { KostId = anggrekId, OfficeId = inactiveOffice.Id, DistanceMeters = 100 }
            ],
            Rooms =
            [
                new Room
                {
                    Id = anggrekRoomId,
                    KostId = anggrekId,
                    Name = "VIP",
                    AvailableRooms = 2,
                    PriceMonthly = 2500000m,
                    CreatedAt = now.AddDays(-1),
                    RoomFacilities = [new RoomFacility { RoomId = anggrekRoomId, FacilityId = ac.Id }]
                }
            ]
        });

        // 4. Draft and Archived kosts (must never appear in catalog)
        await _repository.AddAsync(new KostProperty
        {
            Id = Guid.NewGuid(),
            Name = "Kost Draft",
            Type = KostType.Female,
            Address = "Jl. Soekarno Hatta",
            BasePriceMonthly = 800000m,
            ContactNumber = "6281234567804",
            Status = PublicationStatus.Draft
        });

        await _repository.AddAsync(new KostProperty
        {
            Id = Guid.NewGuid(),
            Name = "Kost Archived",
            Type = KostType.Female,
            Address = "Jl. Soekarno Hatta",
            BasePriceMonthly = 800000m,
            ContactNumber = "6281234567805",
            Status = PublicationStatus.Archived
        });

        return (ac.Id, wifi.Id, salatigaOffice.Id, semarangOffice.Id);
    }
}
