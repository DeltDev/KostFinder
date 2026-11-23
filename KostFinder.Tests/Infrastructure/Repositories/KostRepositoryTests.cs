using FluentAssertions;
using KostFinder.Application.Common.Exceptions;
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
    private static readonly string[] OrderedKostNames = ["Nearest", "Second", "Third", "Fourth"];

    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private KostRepository _repository = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;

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
        var owner = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "owner@test.com",
            FullName = "Owner"
        };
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
        var facility = new Facility
        {
            Name = "Wi-Fi",
            Category = FacilityCategory.Shared,
            IconName = "wifi"
        };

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
            Status = PublicationStatus.Public,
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
            KostFacilities = [new KostFacility { KostId = kostId, FacilityId = facility.Id }],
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
        loaded.KostFacilities.Should().ContainSingle().Which.Facility!.Name.Should().Be("Wi-Fi");
        loaded
            .KostOfficeDistances.Should()
            .ContainSingle()
            .Which.Office!.Name.Should()
            .Be("PT. Formulatrix Indonesia Salatiga");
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
            Status = PublicationStatus.Public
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
        var sharedFacility = new Facility
        {
            Name = "Wi-Fi",
            Category = FacilityCategory.Shared,
            IconName = "wifi"
        };
        var roomFacility = new Facility
        {
            Name = "AC",
            Category = FacilityCategory.Room,
            IconName = "air-vent"
        };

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
            Status = PublicationStatus.Public,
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
                    RoomFacilities =
                    [
                        new RoomFacility { RoomId = roomId, FacilityId = roomFacility.Id }
                    ]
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
        loadedRoom.RoomFacilities.Should().ContainSingle().Which.Facility!.Name.Should().Be("AC");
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
            Status = PublicationStatus.Public,
            KostOfficeDistances =
            [
                new KostOfficeDistance
                {
                    KostId = kostId,
                    OfficeId = activeOffice.Id,
                    DistanceMeters = 500
                },
                new KostOfficeDistance
                {
                    KostId = kostId,
                    OfficeId = inactiveOffice.Id,
                    DistanceMeters = 300
                }
            ]
        };

        await _repository.AddAsync(kost);

        // Act
        var loaded = await _repository.GetByIdWithDetailsAsync(kostId);

        // Assert
        loaded.Should().NotBeNull();
        loaded!
            .KostOfficeDistances.Should()
            .ContainSingle()
            .Which.OfficeId.Should()
            .Be(activeOffice.Id);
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
        result
            .Items.Select(i => i.Name)
            .Should()
            .BeEquivalentTo<string>(["Kost Anggrek", "Kost Mawar", "Kost Melati"]);
        result
            .Items.Should()
            .NotContain(i => i.Name.Contains("Draft") || i.Name.Contains("Archived"));
    }

    [Test]
    public async Task GetPagedAsync_SearchTermAndTypeProvided_FiltersByNameOrAddressAndKostType()
    {
        // Arrange
        await SeedCatalogSampleDataAsync();

        // Act
        var byAddress = await _repository.GetPagedAsync(
            new KostFilterQueryDto { SearchTerm = "soekarno", Type = KostType.Female }
        );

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
        var filtered = await _repository.GetPagedAsync(
            new KostFilterQueryDto
            {
                MinPrice = 900000m,
                MaxPrice = 1500000m,
                SortBy = "price",
                SortDirection = "asc"
            }
        );

        // Assert (900000 < 1500000 numerically even though "900000" > "1500000" lexicographically)
        filtered.TotalCount.Should().Be(2);
        filtered.Items.Select(i => i.Name).Should().ContainInOrder("Kost Melati", "Kost Mawar");
        filtered.Items.Select(i => i.BasePriceMonthly).Should().ContainInOrder(900000m, 1500000m);

        var descending = await _repository.GetPagedAsync(
            new KostFilterQueryDto { SortBy = "price", SortDirection = "desc" }
        );
        descending
            .Items.Select(i => i.BasePriceMonthly)
            .Should()
            .ContainInOrder(2500000m, 1500000m, 900000m);
    }

    [Test]
    public async Task GetPagedAsync_FacilityIdsAcrossKostAndRoomFacilities_RequiresAllFacilities()
    {
        // Arrange
        var seeded = await SeedCatalogSampleDataAsync();

        // Act: AC (Room) + Wi-Fi (Shared)
        var result = await _repository.GetPagedAsync(
            new KostFilterQueryDto { FacilityIds = $"{seeded.AcId},{seeded.WifiId}" }
        );

        // Assert: Kost Mawar (has Wi-Fi + Room AC) and Kost Anggrek (has Wi-Fi + Room AC) match; Kost Melati (Wi-Fi only) does not
        result.TotalCount.Should().Be(2);
        result.Items.Select(i => i.Name).Should().BeEquivalentTo<string>(["Kost Mawar", "Kost Anggrek"]);
    }

    [Test]
    public async Task GetPagedAsync_MaxDistanceAndOptionalOfficeId_FiltersAndSelectsTargetOfficeDistance()
    {
        // Arrange
        var seeded = await SeedCatalogSampleDataAsync();

        // Act: Nearest active office within 2 km (ignores inactive 100m office)
        var nearestWithin2Km = await _repository.GetPagedAsync(
            new KostFilterQueryDto
            {
                MaxDistanceKm = 2,
                SortBy = "distance",
                SortDirection = "asc"
            }
        );

        // Assert
        nearestWithin2Km.TotalCount.Should().Be(2);
        nearestWithin2Km
            .Items.Select(i => i.Name)
            .Should()
            .ContainInOrder("Kost Melati", "Kost Mawar");
        nearestWithin2Km.Items[0].OfficeName.Should().Be("Salatiga Main");
        nearestWithin2Km.Items[0].DistanceToOfficeMeters.Should().Be(600);

        // Act: Explicit Semarang office filter within 3 km
        var semarangWithin3Km = await _repository.GetPagedAsync(
            new KostFilterQueryDto { OfficeId = seeded.SemarangOfficeId, MaxDistanceKm = 3 }
        );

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
        var availableOnly = await _repository.GetPagedAsync(
            new KostFilterQueryDto
            {
                AvailableOnly = true,
                SortBy = "createdAt",
                SortDirection = "desc"
            }
        );

        // Assert
        availableOnly.TotalCount.Should().Be(2);
        availableOnly
            .Items.Select(i => i.Name)
            .Should()
            .ContainInOrder("Kost Anggrek", "Kost Mawar");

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
        var page2 = await _repository.GetPagedAsync(
            new KostFilterQueryDto
            {
                SortBy = "price",
                SortDirection = "asc",
                PageNumber = 2,
                PageSize = 2
            }
        );

        // Assert
        page2.PageNumber.Should().Be(2);
        page2.PageSize.Should().Be(2);
        page2.TotalCount.Should().Be(3);
        page2.TotalPages.Should().Be(2);
        page2.HasPreviousPage.Should().BeTrue();
        page2.HasNextPage.Should().BeFalse();
        page2.Items.Should().ContainSingle().Which.Name.Should().Be("Kost Anggrek");
    }

    [Test]
    public async Task GetPagedAsync_DistanceDescending_OrdersFromFarthestToNearest()
    {
        // Arrange
        await SeedCatalogSampleDataAsync();

        // Act
        var result = await _repository.GetPagedAsync(
            new KostFilterQueryDto { SortBy = "distance", SortDirection = "desc" }
        );

        // Assert: Kost Anggrek (2500m), Kost Mawar (850m), Kost Melati (600m)
        result.TotalCount.Should().Be(3);
        result
            .Items.Select(i => i.Name)
            .Should()
            .ContainInOrder("Kost Anggrek", "Kost Mawar", "Kost Melati");
    }

    [Test]
    public async Task CountRecommendedAsync_MixedRecommendationFlags_ReturnsOnlyRecommendedKosts()
    {
        // Arrange
        await _repository.AddAsync(CreateKost("Kost Recommended", isRecommended: true));
        await _repository.AddAsync(CreateKost("Kost Regular", isRecommended: false));
        await _repository.AddAsync(CreateKost("Kost Recommended Two", isRecommended: true));

        // Act
        var count = await _repository.CountRecommendedAsync();

        // Assert
        count.Should().Be(2);
    }

    [Test]
    public async Task GetHrRecommendedAsync_RecommendedKosts_ReturnsPublicAvailableNearestFirstWithMetrics()
    {
        // Arrange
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
            City = "Yogyakarta",
            Latitude = -7.800000m,
            Longitude = 110.360000m,
            IsActive = false
        };
        _context.Offices.AddRange(salatigaOffice, semarangOffice, inactiveOffice);
        await _context.SaveChangesAsync();

        var authorId = Guid.NewGuid();
        _context.Users.Add(
            new ApplicationUser
            {
                Id = authorId,
                UserName = "user@kostfinder.com",
                NormalizedUserName = "USER@KOSTFINDER.COM",
                Email = "user@kostfinder.com",
                NormalizedEmail = "USER@KOSTFINDER.COM",
                FullName = "Normal User Demo"
            }
        );
        await _context.SaveChangesAsync();

        await _repository.AddAsync(
            CreateKost(
                "Kost Private Near",
                isRecommended: true,
                status: PublicationStatus.Private,
                availableRooms: 1,
                basePriceMonthly: 900000m,
                officeIds: [(salatigaOffice.Id, 400)]
            )
        );
        await _repository.AddAsync(
            CreateKost(
                "Kost Public Far",
                isRecommended: true,
                status: PublicationStatus.Public,
                availableRooms: 0,
                basePriceMonthly: 1500000m,
                officeIds: [(semarangOffice.Id, 3000)]
            )
        );

        var publicNear = CreateKost(
            "Kost Public Near",
            isRecommended: true,
            status: PublicationStatus.Public,
            availableRooms: 2,
            basePriceMonthly: 1450000m,
            officeIds: [(inactiveOffice.Id, 100), (salatigaOffice.Id, 1200)]
        );
        await _repository.AddAsync(publicNear);

        await _repository.AddAsync(
            CreateKost(
                "Kost Not Recommended",
                isRecommended: false,
                status: PublicationStatus.Public,
                availableRooms: 5,
                basePriceMonthly: 1000000m,
                officeIds: [(salatigaOffice.Id, 100)]
            )
        );

        _context.Reviews.AddRange(
            new Review
            {
                Id = Guid.NewGuid(),
                KostId = publicNear.Id,
                UserId = authorId,
                Rating = 5,
                Comment = "Sangat nyaman.",
                CreatedAt = DateTime.UtcNow
            },
            new Review
            {
                Id = Guid.NewGuid(),
                KostId = publicNear.Id,
                UserId = authorId,
                Rating = 4,
                Comment = "Nyaman.",
                CreatedAt = DateTime.UtcNow
            }
        );
        await _context.SaveChangesAsync();

        // Act
        var recommendations = await _repository.GetHrRecommendedAsync(3);

        // Assert
        recommendations
            .Select(item => item.Name)
            .Should()
            .ContainInOrder("Kost Public Near", "Kost Public Far", "Kost Private Near");
        recommendations.Should().NotContain(item => item.Name == "Kost Not Recommended");

        var nearest = recommendations[0];
        nearest.Area.Should().Be("Salatiga");
        nearest.DistanceKm.Should().Be(1.2m);
        nearest.AvailableRooms.Should().Be(2);
        nearest.MonthlyPrice.Should().Be(1450000m);
        nearest.Rating.Should().Be(4.5m);

        recommendations[1].Area.Should().Be("Semarang");
        recommendations[1].DistanceKm.Should().Be(3.0m);
        recommendations[1].Rating.Should().Be(0m);

        recommendations[2].Area.Should().Be("Salatiga");
        recommendations[2].DistanceKm.Should().Be(0.4m);
    }

    [Test]
    public async Task GetHrRecommendedAsync_LimitRequested_ReturnsAtMostThatManyItems()
    {
        // Arrange
        for (var index = 1; index <= 4; index++)
        {
            await _repository.AddAsync(
                CreateKost($"Kost Recommended {index}", isRecommended: true)
            );
        }

        // Act
        var recommendations = await _repository.GetHrRecommendedAsync(2);

        // Assert
        recommendations.Should().HaveCount(2);
    }

    [Test]
    public async Task GetHrRecommendedAsync_NoActiveOffice_FallsBackToAddressWithZeroDistance()
    {
        // Arrange
        var office = new Office
        {
            Id = Guid.NewGuid(),
            Name = "Closed Office",
            Address = "Jl. Lama",
            City = "Salatiga",
            Latitude = -7.360000m,
            Longitude = 110.510000m,
            IsActive = false
        };
        _context.Offices.Add(office);
        await _context.SaveChangesAsync();

        await _repository.AddAsync(
            CreateKost(
                "Kost Tanpa Kantor",
                isRecommended: true,
                status: PublicationStatus.Public,
                address: "Jl. Cempaka No. 9, Salatiga",
                officeIds: [(office.Id, 200)]
            )
        );

        // Act
        var recommendations = await _repository.GetHrRecommendedAsync(3);

        // Assert
        var recommendation = recommendations.Should().ContainSingle().Subject;
        recommendation.Area.Should().Be("Jl. Cempaka No. 9, Salatiga");
        recommendation.DistanceKm.Should().Be(0m);
        recommendation.AvailableRooms.Should().Be(0);
        recommendation.Rating.Should().Be(0m);
    }

    [Test]
    public async Task GetOwnerDashboardKostsAsync_MixedOwners_ReturnsOnlyOwnerKostsWithMetrics()
    {
        // Arrange
        var owner = await SeedOwnerAsync("owner.a@kostfinder.com", "Kost Owner A");
        var otherOwner = await SeedOwnerAsync("owner.b@kostfinder.com", "Kost Owner B");

        var publicKost = CreateKost(
            "Kost Griya Salatiga",
            isRecommended: false,
            status: PublicationStatus.Public,
            availableRooms: 2,
            basePriceMonthly: 1450000m,
            address: "Jl. Diponegoro No. 42, Salatiga"
        );
        publicKost.OwnerId = owner.Id;
        publicKost.Rooms.Add(
            new Room
            {
                Id = Guid.NewGuid(),
                KostId = publicKost.Id,
                Name = "Deluxe",
                AvailableRooms = 0,
                PriceMonthly = 1600000m
            }
        );
        await _repository.AddAsync(publicKost);

        var privateKost = CreateKost(
            "Kost Cendana",
            isRecommended: false,
            status: PublicationStatus.Private,
            availableRooms: 0,
            basePriceMonthly: 1100000m
        );
        privateKost.OwnerId = owner.Id;
        await _repository.AddAsync(privateKost);

        var foreignKost = CreateKost(
            "Kost Melati",
            isRecommended: false,
            status: PublicationStatus.Public,
            availableRooms: 5
        );
        foreignKost.OwnerId = otherOwner.Id;
        await _repository.AddAsync(foreignKost);

        // Act
        var kosts = await _repository.GetOwnerDashboardKostsAsync(owner.Id, 4);

        // Assert
        kosts.Should().HaveCount(2);
        kosts.Should().NotContain(kost => kost.Name == "Kost Melati");

        var griya = kosts.Single(kost => kost.Name == "Kost Griya Salatiga");
        griya.Address.Should().Be("Jl. Diponegoro No. 42, Salatiga");
        griya.Status.Should().Be(PublicationStatus.Public);
        griya.AvailableRooms.Should().Be(2);
        griya.TotalRooms.Should().Be(2);
        griya.MonthlyPrice.Should().Be(1450000m);

        var cendana = kosts.Single(kost => kost.Name == "Kost Cendana");
        cendana.Status.Should().Be(PublicationStatus.Private);
        cendana.AvailableRooms.Should().Be(0);
        cendana.TotalRooms.Should().Be(1);
    }

    [Test]
    public async Task GetOwnerDashboardKostsAsync_MoreKostsThanLimit_ReturnsNewestFirst()
    {
        // Arrange
        var owner = await SeedOwnerAsync("owner.a@kostfinder.com", "Kost Owner A");

        for (var index = 1; index <= 5; index++)
        {
            var kost = CreateKost($"Kost {index}", isRecommended: false);
            kost.OwnerId = owner.Id;
            kost.CreatedAt = new DateTime(2026, 11, index, 0, 0, 0, DateTimeKind.Utc);
            await _repository.AddAsync(kost);
        }

        // Act
        var kosts = await _repository.GetOwnerDashboardKostsAsync(owner.Id, 4);

        // Assert
        kosts.Should().HaveCount(4);
        kosts
            .Select(kost => kost.Name)
            .Should()
            .ContainInOrder("Kost 5", "Kost 4", "Kost 3", "Kost 2");
    }

    [Test]
    public async Task GetOwnerDashboardKostsAsync_SoftDeletedKost_ExcludesIt()
    {
        // Arrange
        var owner = await SeedOwnerAsync("owner.a@kostfinder.com", "Kost Owner A");

        var active = CreateKost("Kost Aktif", isRecommended: false);
        active.OwnerId = owner.Id;
        await _repository.AddAsync(active);

        var deleted = CreateKost("Kost Terhapus", isRecommended: false);
        deleted.OwnerId = owner.Id;
        deleted.DeletedAt = DateTime.UtcNow;
        await _repository.AddAsync(deleted);

        // Act
        var kosts = await _repository.GetOwnerDashboardKostsAsync(owner.Id, 4);

        // Assert
        kosts.Should().ContainSingle().Which.Name.Should().Be("Kost Aktif");
    }

    private static KostProperty CreateKost(
        string name,
        bool isRecommended,
        PublicationStatus status = PublicationStatus.Private,
        int availableRooms = 0,
        decimal basePriceMonthly = 1000000m,
        string address = "Jl. Contoh No. 1",
        IReadOnlyList<(Guid OfficeId, int DistanceMeters)>? officeIds = null
    )
    {
        var kostId = Guid.NewGuid();
        return new KostProperty
        {
            Id = kostId,
            Name = name,
            Description = "Deskripsi",
            Type = KostType.Mixed,
            Address = address,
            Latitude = -7.360000m,
            Longitude = 110.510000m,
            GmapsUrl = string.Empty,
            BasePriceMonthly = basePriceMonthly,
            ContactName = "Pemilik",
            ContactNumber = "6281234567890",
            Status = status,
            IsRecommended = isRecommended,
            KostOfficeDistances =
                officeIds
                    ?.Select(distance => new KostOfficeDistance
                    {
                        KostId = kostId,
                        OfficeId = distance.OfficeId,
                        DistanceMeters = distance.DistanceMeters
                    })
                    .ToList()
                ?? [],
            Rooms =
            [
                new Room
                {
                    Id = Guid.NewGuid(),
                    KostId = kostId,
                    Name = "Standard",
                    AvailableRooms = availableRooms,
                    PriceMonthly = basePriceMonthly
                }
            ]
        };
    }

    private async Task<ApplicationUser> SeedOwnerAsync(string email, string fullName)
    {
        var owner = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            FullName = fullName
        };

        _context.Users.Add(owner);
        await _context.SaveChangesAsync();

        return owner;
    }

    private async Task<(
        int AcId,
        int WifiId,
        Guid SalatigaOfficeId,
        Guid SemarangOfficeId
    )> SeedCatalogSampleDataAsync()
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

        var ac = new Facility
        {
            Name = "AC",
            Category = FacilityCategory.Room,
            IconName = "air-vent"
        };
        var wifi = new Facility
        {
            Name = "Wi-Fi",
            Category = FacilityCategory.Shared,
            IconName = "wifi"
        };

        _context.Offices.AddRange(salatigaOffice, semarangOffice, inactiveOffice);
        _context.Facilities.AddRange(ac, wifi);
        await _context.SaveChangesAsync();

        var now = DateTime.UtcNow;

        // 1. Kost Melati (Published, Female, 900k, 600m to Salatiga, Wi-Fi only, 0 available rooms)
        var melatiId = Guid.NewGuid();
        await _repository.AddAsync(
            new KostProperty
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
                Status = PublicationStatus.Public,
                CreatedAt = now.AddDays(-3),
                KostFacilities = [new KostFacility { KostId = melatiId, FacilityId = wifi.Id }],
                KostOfficeDistances =
                [
                    new KostOfficeDistance
                    {
                        KostId = melatiId,
                        OfficeId = salatigaOffice.Id,
                        DistanceMeters = 600
                    },
                    new KostOfficeDistance
                    {
                        KostId = melatiId,
                        OfficeId = semarangOffice.Id,
                        DistanceMeters = 45000
                    }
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
            }
        );

        // 2. Kost Mawar (Published, Female, 1.5M, 1500m to Salatiga, Wi-Fi + Room AC, 3 available rooms)
        var mawarId = Guid.NewGuid();
        var mawarRoomId = Guid.NewGuid();
        await _repository.AddAsync(
            new KostProperty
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
                Status = PublicationStatus.Public,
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
                    new KostOfficeDistance
                    {
                        KostId = mawarId,
                        OfficeId = salatigaOffice.Id,
                        DistanceMeters = 1500
                    },
                    new KostOfficeDistance
                    {
                        KostId = mawarId,
                        OfficeId = semarangOffice.Id,
                        DistanceMeters = 44000
                    }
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
                        RoomFacilities =
                        [
                            new RoomFacility { RoomId = mawarRoomId, FacilityId = ac.Id }
                        ]
                    }
                ]
            }
        );

        // 3. Kost Anggrek (Published, Male, 2.5M, 2500m to Semarang, 100m to inactiveOffice, Wi-Fi + Room AC, 2 available rooms)
        var anggrekId = Guid.NewGuid();
        var anggrekRoomId = Guid.NewGuid();
        await _repository.AddAsync(
            new KostProperty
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
                Status = PublicationStatus.Public,
                CreatedAt = now.AddDays(-1),
                KostFacilities = [new KostFacility { KostId = anggrekId, FacilityId = wifi.Id }],
                KostOfficeDistances =
                [
                    new KostOfficeDistance
                    {
                        KostId = anggrekId,
                        OfficeId = salatigaOffice.Id,
                        DistanceMeters = 46000
                    },
                    new KostOfficeDistance
                    {
                        KostId = anggrekId,
                        OfficeId = semarangOffice.Id,
                        DistanceMeters = 2500
                    },
                    new KostOfficeDistance
                    {
                        KostId = anggrekId,
                        OfficeId = inactiveOffice.Id,
                        DistanceMeters = 100
                    }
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
                        RoomFacilities =
                        [
                            new RoomFacility { RoomId = anggrekRoomId, FacilityId = ac.Id }
                        ]
                    }
                ]
            }
        );

        // 4. Draft and Archived kosts (must never appear in catalog)
        await _repository.AddAsync(
            new KostProperty
            {
                Id = Guid.NewGuid(),
                Name = "Kost Draft",
                Type = KostType.Female,
                Address = "Jl. Soekarno Hatta",
                BasePriceMonthly = 800000m,
                ContactNumber = "6281234567804",
                Status = PublicationStatus.Private
            }
        );

        await _repository.AddAsync(
            new KostProperty
            {
                Id = Guid.NewGuid(),
                Name = "Kost Archived",
                Type = KostType.Female,
                Address = "Jl. Soekarno Hatta",
                BasePriceMonthly = 800000m,
                ContactNumber = "6281234567805",
                Status = PublicationStatus.Private
            }
        );

        return (ac.Id, wifi.Id, salatigaOffice.Id, semarangOffice.Id);
    }

    [Test]
    public async Task UpdateAsync_ValidChanges_UpdatesScalarsReplacesImagesSyncsFacilitiesAndPreservesProtectedFields()
    {
        // Arrange
        var creator = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "creator@test.com",
            FullName = "Creator"
        };
        var newOwner = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "newowner@test.com",
            FullName = "New Owner"
        };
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
        var wifi = new Facility
        {
            Name = "Wi-Fi",
            Category = FacilityCategory.Shared,
            IconName = "wifi"
        };
        var cctv = new Facility
        {
            Name = "CCTV",
            Category = FacilityCategory.Environment,
            IconName = "cctv"
        };
        var curfew = new Facility
        {
            Name = "Jam Malam",
            Category = FacilityCategory.Policy,
            IconName = "moon"
        };

        _context.Users.AddRange(creator, newOwner);
        _context.Offices.Add(office);
        _context.Facilities.AddRange(wifi, cctv, curfew);
        await _context.SaveChangesAsync();

        var kostId = Guid.NewGuid();
        var createdAt = new DateTime(2026, 11, 1, 8, 0, 0, DateTimeKind.Utc);
        var roomId = Guid.NewGuid();
        await _repository.AddAsync(
            new KostProperty
            {
                Id = kostId,
                OwnerId = creator.Id,
                CreatedByUserId = creator.Id,
                CreatedAt = createdAt,
                Name = "Kost Lama",
                Description = "Deskripsi lama",
                Type = KostType.Female,
                Address = "Alamat lama",
                Latitude = -7.360000m,
                Longitude = 110.510000m,
                GmapsUrl = "https://maps.google.com/?q=1,1",
                BasePriceMonthly = 1250000m,
                ContactName = "Bu Lama",
                ContactNumber = "6281111111111",
                Status = PublicationStatus.Public,
                Images =
                [
                    new KostImage
                    {
                        Id = Guid.NewGuid(),
                        KostId = kostId,
                        ImagePath = "/images/Kosts/old.webp",
                        ThumbnailPath = "/images/Kosts/old-thumb.webp",
                        Caption = "Old",
                        DisplayOrder = 0
                    }
                ],
                KostFacilities =
                [
                    new KostFacility { KostId = kostId, FacilityId = wifi.Id },
                    new KostFacility { KostId = kostId, FacilityId = cctv.Id }
                ],
                KostOfficeDistances =
                [
                    new KostOfficeDistance
                    {
                        KostId = kostId,
                        OfficeId = office.Id,
                        DistanceMeters = 850,
                        UpdatedAt = createdAt
                    }
                ],
                Rooms =
                [
                    new Room
                    {
                        Id = roomId,
                        KostId = kostId,
                        Name = "Standard",
                        AvailableRooms = 2,
                        PriceMonthly = 1250000m,
                        CreatedAt = createdAt
                    }
                ]
            }
        );

        _context.ChangeTracker.Clear();

        var updatedAt = new DateTime(2026, 11, 11, 10, 0, 0, DateTimeKind.Utc);
        var updatedKost = new KostProperty
        {
            Id = kostId,
            OwnerId = newOwner.Id,
            Name = "Kost Baru",
            Description = "Deskripsi baru",
            Type = KostType.Mixed,
            Address = "Alamat baru",
            Latitude = -7.370000m,
            Longitude = 110.520000m,
            GmapsUrl = "https://maps.google.com/?q=2,2",
            ContactName = "Pak Baru",
            ContactNumber = "6282222222222",
            UpdatedByUserId = newOwner.Id,
            UpdatedAt = updatedAt,
            Images =
            [
                new KostImage
                {
                    Id = Guid.NewGuid(),
                    KostId = kostId,
                    ImagePath = "/images/Kosts/new.webp",
                    ThumbnailPath = "/images/Kosts/new-thumb.webp",
                    Caption = "New",
                    DisplayOrder = 0
                }
            ],
            KostFacilities =
            [
                new KostFacility { KostId = kostId, FacilityId = wifi.Id },
                new KostFacility { KostId = kostId, FacilityId = curfew.Id }
            ]
        };

        // Act
        var updated = await _repository.UpdateAsync(
            updatedKost,
            [
                new KostOfficeDistance
                {
                    KostId = kostId,
                    OfficeId = office.Id,
                    DistanceMeters = 740,
                    UpdatedAt = updatedAt
                }
            ]
        );
        var loaded = await _repository.GetByIdWithDetailsAsync(kostId);

        // Assert
        updated.Should().BeTrue();
        loaded.Should().NotBeNull();
        loaded!.OwnerId.Should().Be(newOwner.Id);
        loaded.Name.Should().Be("Kost Baru");
        loaded.Description.Should().Be("Deskripsi baru");
        loaded.Type.Should().Be(KostType.Mixed);
        loaded.Address.Should().Be("Alamat baru");
        loaded.Latitude.Should().Be(-7.370000m);
        loaded.Longitude.Should().Be(110.520000m);
        loaded.GmapsUrl.Should().Be("https://maps.google.com/?q=2,2");
        loaded.ContactName.Should().Be("Pak Baru");
        loaded.ContactNumber.Should().Be("6282222222222");
        loaded.UpdatedByUserId.Should().Be(newOwner.Id);
        loaded.UpdatedAt.Should().Be(updatedAt);

        // Protected fields & Rooms must remain untouched
        loaded.BasePriceMonthly.Should().Be(1250000m);
        loaded.Status.Should().Be(PublicationStatus.Public);
        loaded.CreatedByUserId.Should().Be(creator.Id);
        loaded.CreatedAt.Should().Be(createdAt);
        loaded.Rooms.Should().ContainSingle().Which.Id.Should().Be(roomId);

        // Images & Facilities & Distances
        loaded
            .Images.Should()
            .ContainSingle()
            .Which.ImagePath.Should()
            .Be("/images/Kosts/new.webp");
        loaded
            .KostFacilities.Select(kf => kf.FacilityId)
            .Should()
            .BeEquivalentTo([wifi.Id, curfew.Id]);
        loaded.KostOfficeDistances.Should().ContainSingle().Which.DistanceMeters.Should().Be(740);
    }

    [Test]
    public async Task UpdateAsync_NullRecalculatedDistances_LeavesExistingDistancesUntouched()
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
        _context.Offices.Add(office);
        await _context.SaveChangesAsync();

        var kostId = Guid.NewGuid();
        var originalTimestamp = new DateTime(2026, 11, 1, 8, 0, 0, DateTimeKind.Utc);
        await _repository.AddAsync(
            new KostProperty
            {
                Id = kostId,
                Name = "Kost Awal",
                Type = KostType.Male,
                Address = "Jl. Awal",
                Latitude = -7.360000m,
                Longitude = 110.510000m,
                ContactNumber = "6281111111111",
                CreatedAt = originalTimestamp,
                KostOfficeDistances =
                [
                    new KostOfficeDistance
                    {
                        KostId = kostId,
                        OfficeId = office.Id,
                        DistanceMeters = 910,
                        UpdatedAt = originalTimestamp
                    }
                ]
            }
        );

        _context.ChangeTracker.Clear();

        var updatedKost = new KostProperty
        {
            Id = kostId,
            Name = "Kost Diubah",
            Type = KostType.Male,
            Address = "Jl. Diubah",
            Latitude = -7.360000m,
            Longitude = 110.510000m,
            ContactNumber = "6281111111111",
            UpdatedAt = DateTime.UtcNow
        };

        // Act
        var updated = await _repository.UpdateAsync(updatedKost, recalculatedDistances: null);
        var loaded = await _repository.GetByIdWithDetailsAsync(kostId);

        // Assert
        updated.Should().BeTrue();
        loaded!.KostOfficeDistances.Should().ContainSingle();
        loaded.KostOfficeDistances.Single().DistanceMeters.Should().Be(910);
        loaded.KostOfficeDistances.Single().UpdatedAt.Should().Be(originalTimestamp);
    }

    [Test]
    public async Task UpdateAsync_NonExistentId_ReturnsFalse()
    {
        // Arrange
        var kost = new KostProperty { Id = Guid.NewGuid(), Name = "Missing" };

        // Act
        var updated = await _repository.UpdateAsync(kost, recalculatedDistances: null);

        // Assert
        updated.Should().BeFalse();
    }

    [Test]
    public async Task UpdateAsync_ConcurrencyStampMismatch_ThrowsConcurrencyConflictException()
    {
        // Arrange
        var creator = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "creator@test.com",
            FullName = "Creator"
        };
        _context.Users.Add(creator);
        await _context.SaveChangesAsync();

        var kostId = Guid.NewGuid();
        var kost = new KostProperty
        {
            Id = kostId,
            OwnerId = creator.Id,
            CreatedByUserId = creator.Id,
            Name = "Kost Original",
            Address = "Alamat Asli",
            ConcurrencyStamp = "original-stamp-1234"
        };
        await _repository.AddAsync(kost);

        var updateTarget = new KostProperty
        {
            Id = kostId,
            Name = "Kost Updated",
            ConcurrencyStamp = "stale-stamp-9999"
        };

        // Act & Assert
        var act = () => _repository.UpdateAsync(updateTarget, recalculatedDistances: null);
        await act.Should()
            .ThrowAsync<ConcurrencyConflictException>()
            .WithMessage("*modified by another user*");
    }

    [Test]
    public async Task UpdateAsync_ValidUpdate_RotatesConcurrencyStampAndSucceeds()
    {
        // Arrange
        var creator = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "creator@test.com",
            FullName = "Creator"
        };
        _context.Users.Add(creator);
        await _context.SaveChangesAsync();

        const string initialStamp = "initial-concurrency-stamp";
        var kostId = Guid.NewGuid();
        var kost = new KostProperty
        {
            Id = kostId,
            OwnerId = creator.Id,
            CreatedByUserId = creator.Id,
            Name = "Kost Original",
            Address = "Alamat Asli",
            ConcurrencyStamp = initialStamp
        };
        await _repository.AddAsync(kost);

        var updateTarget = new KostProperty
        {
            Id = kostId,
            Name = "Kost Updated",
            ConcurrencyStamp = initialStamp
        };

        // Act
        var updated = await _repository.UpdateAsync(updateTarget, recalculatedDistances: null);

        // Assert
        updated.Should().BeTrue();
        var persisted = await _context
            .KostProperties.AsNoTracking()
            .FirstOrDefaultAsync(k => k.Id == kostId);
        persisted.Should().NotBeNull();
        persisted!.ConcurrencyStamp.Should().NotBe(initialStamp);
        persisted.ConcurrencyStamp.Should().NotBeNullOrWhiteSpace();
    }

    [Test]
    public async Task GetAllCoordinatesAsync_KostsExist_ReturnsIdLatitudeAndLongitudeForAllKosts()
    {
        // Arrange
        var kost1Id = Guid.NewGuid();
        var kost2Id = Guid.NewGuid();
        _context.KostProperties.AddRange(
            new KostProperty
            {
                Id = kost1Id,
                Name = "Kost 1",
                Address = "Addr 1",
                Latitude = -7.361234m,
                Longitude = 110.511234m,
                ContactNumber = "6281111111111",
                Status = PublicationStatus.Public
            },
            new KostProperty
            {
                Id = kost2Id,
                Name = "Kost 2",
                Address = "Addr 2",
                Latitude = -6.961234m,
                Longitude = 110.331234m,
                ContactNumber = "6282222222222",
                Status = PublicationStatus.Private
            }
        );
        await _context.SaveChangesAsync();

        // Act
        var coordinates = await _repository.GetAllCoordinatesAsync();

        // Assert
        coordinates
            .Should()
            .BeEquivalentTo(
                new KostCoordinateDto[]
                {
                    new(kost1Id, -7.361234m, 110.511234m),
                    new(kost2Id, -6.961234m, 110.331234m)
                }
            );
    }

    [Test]
    public async Task HasRoomsAsync_KostWithRooms_ReturnsTrue()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        await _repository.AddAsync(
            new KostProperty
            {
                Id = kostId,
                Name = "Kost Berisi Kamar",
                Type = KostType.Mixed,
                Address = "Jl. Raya",
                Latitude = -7.360000m,
                Longitude = 110.510000m,
                ContactNumber = "6281111111111",
                Rooms =
                [
                    new Room
                    {
                        Id = Guid.NewGuid(),
                        KostId = kostId,
                        Name = "Standard",
                        AvailableRooms = 2,
                        PriceMonthly = 1000000m
                    }
                ]
            }
        );

        // Act
        var hasRooms = await _repository.HasRoomsAsync(kostId);

        // Assert
        hasRooms.Should().BeTrue();
    }

    [Test]
    public async Task HasRoomsAsync_KostWithoutRooms_ReturnsFalse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        await _repository.AddAsync(
            new KostProperty
            {
                Id = kostId,
                Name = "Kost Kosong",
                Type = KostType.Female,
                Address = "Jl. Kosong",
                Latitude = -7.360000m,
                Longitude = 110.510000m,
                ContactNumber = "6281111111111"
            }
        );

        // Act
        var hasRooms = await _repository.HasRoomsAsync(kostId);

        // Assert
        hasRooms.Should().BeFalse();
    }

    [Test]
    public async Task UpdateStatusAsync_ExistingKostWithChangedStatus_UpdatesStatusAndAuditFieldsOnly()
    {
        // Arrange
        var modifier = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "modifier@test.com",
            FullName = "Modifier"
        };
        _context.Users.Add(modifier);
        await _context.SaveChangesAsync();

        var kostId = Guid.NewGuid();
        var createdAt = new DateTime(2026, 11, 1, 8, 0, 0, DateTimeKind.Utc);
        await _repository.AddAsync(
            new KostProperty
            {
                Id = kostId,
                Name = "Kost Status",
                Type = KostType.Mixed,
                Address = "Jl. Status",
                Latitude = -7.360000m,
                Longitude = 110.510000m,
                BasePriceMonthly = 1200000m,
                ContactNumber = "6281111111111",
                Status = PublicationStatus.Private,
                CreatedAt = createdAt,
                Rooms =
                [
                    new Room
                    {
                        Id = Guid.NewGuid(),
                        KostId = kostId,
                        Name = "Standard",
                        AvailableRooms = 1,
                        PriceMonthly = 1200000m,
                        CreatedAt = createdAt
                    }
                ]
            }
        );

        _context.ChangeTracker.Clear();
        var updatedAt = new DateTime(2026, 11, 12, 10, 0, 0, DateTimeKind.Utc);

        // Act
        var updated = await _repository.UpdateStatusAsync(
            kostId,
            PublicationStatus.Public,
            modifier.Id,
            updatedAt
        );
        var loaded = await _repository.GetByIdWithDetailsAsync(kostId);

        // Assert
        updated.Should().BeTrue();
        loaded.Should().NotBeNull();
        loaded!.Status.Should().Be(PublicationStatus.Public);
        loaded.UpdatedByUserId.Should().Be(modifier.Id);
        loaded.UpdatedAt.Should().Be(updatedAt);
        loaded.BasePriceMonthly.Should().Be(1200000m);
        loaded.CreatedAt.Should().Be(createdAt);
        loaded.Rooms.Should().ContainSingle();
    }

    [Test]
    public async Task UpdateStatusAsync_SameStatus_LeavesAuditFieldsUnchangedAndReturnsTrue()
    {
        // Arrange
        var originalModifier = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "orig@test.com",
            FullName = "Orig"
        };
        var caller = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "caller@test.com",
            FullName = "Caller"
        };
        _context.Users.AddRange(originalModifier, caller);
        await _context.SaveChangesAsync();

        var kostId = Guid.NewGuid();
        var originalUpdatedAt = new DateTime(2026, 11, 5, 9, 0, 0, DateTimeKind.Utc);
        await _repository.AddAsync(
            new KostProperty
            {
                Id = kostId,
                Name = "Kost Idempotent",
                Type = KostType.Male,
                Address = "Jl. Idempotent",
                Latitude = -7.360000m,
                Longitude = 110.510000m,
                ContactNumber = "6281111111111",
                Status = PublicationStatus.Private,
                UpdatedByUserId = originalModifier.Id,
                UpdatedAt = originalUpdatedAt
            }
        );

        _context.ChangeTracker.Clear();

        // Act
        var updated = await _repository.UpdateStatusAsync(
            kostId,
            PublicationStatus.Private,
            caller.Id,
            DateTime.UtcNow
        );
        var loaded = await _repository.GetByIdAsync(kostId);

        // Assert
        updated.Should().BeTrue();
        loaded!.Status.Should().Be(PublicationStatus.Private);
        loaded.UpdatedByUserId.Should().Be(originalModifier.Id);
        loaded.UpdatedAt.Should().Be(originalUpdatedAt);
    }

    [Test]
    public async Task UpdateStatusAsync_NonExistentId_ReturnsFalse()
    {
        // Act
        var updated = await _repository.UpdateStatusAsync(
            Guid.NewGuid(),
            PublicationStatus.Public,
            Guid.NewGuid(),
            DateTime.UtcNow
        );

        // Assert
        updated.Should().BeFalse();
    }

    [Test]
    public async Task AssignOwnerAsync_ExistingKostWithoutOwner_AssignsOwnerAndRotatesStamp()
    {
        // Arrange
        var owner = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "assign-owner@test.com",
            FullName = "Assign Owner"
        };
        var modifier = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "assign-modifier@test.com",
            FullName = "Assign Modifier"
        };
        _context.Users.AddRange(owner, modifier);
        await _context.SaveChangesAsync();

        var kostId = Guid.NewGuid();
        await _repository.AddAsync(
            new KostProperty
            {
                Id = kostId,
                Name = "Kost Assign",
                Type = KostType.Mixed,
                Address = "Jl. Assign",
                Latitude = -7.360000m,
                Longitude = 110.510000m,
                BasePriceMonthly = 1200000m,
                ContactNumber = "6281111111111",
                Status = PublicationStatus.Private
            }
        );

        var originalStamp = (await _repository.GetByIdAsync(kostId))!.ConcurrencyStamp;
        _context.ChangeTracker.Clear();
        var updatedAt = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

        // Act
        var updated = await _repository.AssignOwnerAsync(
            kostId,
            owner.Id,
            modifier.Id,
            updatedAt
        );
        var loaded = await _repository.GetByIdAsync(kostId);

        // Assert
        updated.Should().BeTrue();
        loaded.Should().NotBeNull();
        loaded!.OwnerId.Should().Be(owner.Id);
        loaded.UpdatedByUserId.Should().Be(modifier.Id);
        loaded.UpdatedAt.Should().Be(updatedAt);
        loaded.ConcurrencyStamp.Should().NotBeNullOrWhiteSpace();
        loaded.ConcurrencyStamp.Should().NotBe(originalStamp);
    }

    [Test]
    public async Task AssignOwnerAsync_ExistingKostWithOwner_ReplacesOwner()
    {
        // Arrange
        var previousOwner = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "previous-owner@test.com",
            FullName = "Previous Owner"
        };
        var newOwner = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "new-owner@test.com",
            FullName = "New Owner"
        };
        var modifier = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "replace-modifier@test.com",
            FullName = "Replace Modifier"
        };
        _context.Users.AddRange(previousOwner, newOwner, modifier);
        await _context.SaveChangesAsync();

        var kostId = Guid.NewGuid();
        await _repository.AddAsync(
            new KostProperty
            {
                Id = kostId,
                Name = "Kost Replace Owner",
                Type = KostType.Mixed,
                Address = "Jl. Replace",
                Latitude = -7.360000m,
                Longitude = 110.510000m,
                ContactNumber = "6281111111111",
                OwnerId = previousOwner.Id
            }
        );

        _context.ChangeTracker.Clear();

        // Act
        var updated = await _repository.AssignOwnerAsync(
            kostId,
            newOwner.Id,
            modifier.Id,
            DateTime.UtcNow
        );
        var loaded = await _repository.GetByIdAsync(kostId);

        // Assert
        updated.Should().BeTrue();
        loaded!.OwnerId.Should().Be(newOwner.Id);
    }

    [Test]
    public async Task AssignOwnerAsync_NullOwnerId_ClearsOwner()
    {
        // Arrange
        var owner = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "clear-owner@test.com",
            FullName = "Clear Owner"
        };
        var modifier = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "clear-modifier@test.com",
            FullName = "Clear Modifier"
        };
        _context.Users.AddRange(owner, modifier);
        await _context.SaveChangesAsync();

        var kostId = Guid.NewGuid();
        await _repository.AddAsync(
            new KostProperty
            {
                Id = kostId,
                Name = "Kost Clear Owner",
                Type = KostType.Mixed,
                Address = "Jl. Clear",
                Latitude = -7.360000m,
                Longitude = 110.510000m,
                ContactNumber = "6281111111111",
                OwnerId = owner.Id
            }
        );

        _context.ChangeTracker.Clear();

        // Act
        var updated = await _repository.AssignOwnerAsync(
            kostId,
            null,
            modifier.Id,
            DateTime.UtcNow
        );
        var loaded = await _repository.GetByIdAsync(kostId);

        // Assert
        updated.Should().BeTrue();
        loaded!.OwnerId.Should().BeNull();
    }

    [Test]
    public async Task AssignOwnerAsync_SameOwner_ReturnsTrueWithoutRotatingStamp()
    {
        // Arrange
        var owner = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "same-owner@test.com",
            FullName = "Same Owner"
        };
        var modifier = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "same-modifier@test.com",
            FullName = "Same Modifier"
        };
        _context.Users.AddRange(owner, modifier);
        await _context.SaveChangesAsync();

        var kostId = Guid.NewGuid();
        await _repository.AddAsync(
            new KostProperty
            {
                Id = kostId,
                Name = "Kost Same Owner",
                Type = KostType.Mixed,
                Address = "Jl. Same",
                Latitude = -7.360000m,
                Longitude = 110.510000m,
                ContactNumber = "6281111111111",
                OwnerId = owner.Id
            }
        );

        var original = await _repository.GetByIdAsync(kostId);
        var originalStamp = original!.ConcurrencyStamp;
        var originalUpdatedAt = original.UpdatedAt;
        _context.ChangeTracker.Clear();

        // Act
        var updated = await _repository.AssignOwnerAsync(
            kostId,
            owner.Id,
            modifier.Id,
            DateTime.UtcNow
        );
        var loaded = await _repository.GetByIdAsync(kostId);

        // Assert
        updated.Should().BeTrue();
        loaded!.OwnerId.Should().Be(owner.Id);
        loaded.ConcurrencyStamp.Should().Be(originalStamp);
        loaded.UpdatedAt.Should().Be(originalUpdatedAt);
    }

    [Test]
    public async Task AssignOwnerAsync_KostDoesNotExist_ReturnsFalse()
    {
        // Act
        var updated = await _repository.AssignOwnerAsync(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow
        );

        // Assert
        updated.Should().BeFalse();
    }

    [Test]
    public async Task AssignOwnerAsync_SoftDeletedKost_ReturnsFalse()
    {
        // Arrange
        var owner = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "deleted-kost-owner@test.com",
            FullName = "Deleted Kost Owner"
        };
        var modifier = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "deleted-kost-modifier@test.com",
            FullName = "Deleted Kost Modifier"
        };
        _context.Users.AddRange(owner, modifier);
        await _context.SaveChangesAsync();

        var kostId = Guid.NewGuid();
        await _repository.AddAsync(
            new KostProperty
            {
                Id = kostId,
                Name = "Kost Deleted",
                Type = KostType.Mixed,
                Address = "Jl. Deleted",
                Latitude = -7.360000m,
                Longitude = 110.510000m,
                ContactNumber = "6281111111111"
            }
        );
        await _repository.DeleteAsync(kostId, modifier.Id, DateTime.UtcNow);
        _context.ChangeTracker.Clear();

        // Act
        var updated = await _repository.AssignOwnerAsync(
            kostId,
            owner.Id,
            modifier.Id,
            DateTime.UtcNow
        );

        // Assert
        updated.Should().BeFalse();
    }

    [Test]
    public async Task DeleteAsync_ExistingKost_SetsDeletedAtAuditFieldsAndPreservesRowAndRelations()
    {
        // Arrange
        var owner = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "owner-del@test.com",
            FullName = "Owner"
        };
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
        var wifi = new Facility
        {
            Name = "Wi-Fi",
            Category = FacilityCategory.Shared,
            IconName = "wifi"
        };
        _context.Users.Add(owner);
        _context.Offices.Add(office);
        _context.Facilities.Add(wifi);
        await _context.SaveChangesAsync();

        var kostId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var createdAt = new DateTime(2026, 11, 1, 8, 0, 0, DateTimeKind.Utc);
        await _repository.AddAsync(
            new KostProperty
            {
                Id = kostId,
                OwnerId = owner.Id,
                CreatedByUserId = owner.Id,
                Name = "Kost Soft Delete",
                Type = KostType.Mixed,
                Address = "Jl. Soft Delete No. 1",
                Latitude = -7.360000m,
                Longitude = 110.510000m,
                BasePriceMonthly = 1200000m,
                ContactNumber = "6281111111111",
                Status = PublicationStatus.Public,
                CreatedAt = createdAt,
                Images =
                [
                    new KostImage
                    {
                        Id = Guid.NewGuid(),
                        KostId = kostId,
                        ImagePath = "/images/Kosts/del.webp",
                        ThumbnailPath = "/images/Kosts/del-thumb.webp",
                        DisplayOrder = 0
                    }
                ],
                KostFacilities = [new KostFacility { KostId = kostId, FacilityId = wifi.Id }],
                KostOfficeDistances =
                [
                    new KostOfficeDistance
                    {
                        KostId = kostId,
                        OfficeId = office.Id,
                        DistanceMeters = 800,
                        UpdatedAt = createdAt
                    }
                ],
                Rooms =
                [
                    new Room
                    {
                        Id = roomId,
                        KostId = kostId,
                        Name = "Standard",
                        AvailableRooms = 2,
                        PriceMonthly = 1200000m,
                        CreatedAt = createdAt
                    }
                ]
            }
        );

        _context.ChangeTracker.Clear();
        var deletedAt = new DateTime(2026, 11, 12, 12, 0, 0, DateTimeKind.Utc);

        // Act
        var deleted = await _repository.DeleteAsync(kostId, owner.Id, deletedAt);

        // Assert
        deleted.Should().BeTrue();

        var filtered = await _repository.GetByIdAsync(kostId);
        filtered.Should().BeNull();

        var persisted = await _context
            .KostProperties.IgnoreQueryFilters()
            .Include(k => k.Rooms)
            .Include(k => k.Images)
            .Include(k => k.KostFacilities)
            .Include(k => k.KostOfficeDistances)
            .AsNoTracking()
            .SingleAsync(k => k.Id == kostId);

        persisted.DeletedAt.Should().Be(deletedAt);
        persisted.UpdatedAt.Should().Be(deletedAt);
        persisted.UpdatedByUserId.Should().Be(owner.Id);
        persisted.Status.Should().Be(PublicationStatus.Public);
        persisted.BasePriceMonthly.Should().Be(1200000m);
        persisted.Rooms.Should().ContainSingle().Which.Id.Should().Be(roomId);
        persisted.Images.Should().ContainSingle();
        persisted.KostFacilities.Should().ContainSingle();
        persisted.KostOfficeDistances.Should().ContainSingle();
    }

    [Test]
    public async Task DeleteAsync_AlreadySoftDeletedKost_ReturnsFalse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var deleterId = Guid.NewGuid();
        await _repository.AddAsync(
            new KostProperty
            {
                Id = kostId,
                Name = "Kost Sudah Dihapus",
                Type = KostType.Female,
                Address = "Jl. Terhapus",
                Latitude = -7.360000m,
                Longitude = 110.510000m,
                ContactNumber = "6281111111111",
                DeletedAt = DateTime.UtcNow.AddDays(-1)
            }
        );

        // Act
        var deleted = await _repository.DeleteAsync(kostId, deleterId, DateTime.UtcNow);

        // Assert
        deleted.Should().BeFalse();
    }

    [Test]
    public async Task DeleteAsync_NonExistentId_ReturnsFalse()
    {
        // Act
        var deleted = await _repository.DeleteAsync(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow
        );

        // Assert
        deleted.Should().BeFalse();
    }

    [Test]
    public async Task RestoreAsync_SoftDeletedKost_ClearsDeletedAtAndUpdatesAuditFields()
    {
        // Arrange
        var restorer = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "restorer@test.com",
            FullName = "Restorer"
        };
        _context.Users.Add(restorer);
        await _context.SaveChangesAsync();

        var kostId = Guid.NewGuid();
        var restorerId = restorer.Id;
        var restoredAt = new DateTime(2026, 11, 16, 10, 0, 0, DateTimeKind.Utc);

        _context.KostProperties.Add(
            new KostProperty
            {
                Id = kostId,
                Name = "Kost Pemulihan",
                Type = KostType.Mixed,
                Address = "Jl. Pemulihan",
                Latitude = -7.35m,
                Longitude = 110.50m,
                ContactNumber = "08123456789",
                DeletedAt = DateTime.UtcNow.AddDays(-1)
            }
        );
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        // Act
        var restored = await _repository.RestoreAsync(kostId, restorerId, restoredAt);
        _context.ChangeTracker.Clear();

        // Assert
        restored.Should().BeTrue();
        var saved = await _context.KostProperties.FirstOrDefaultAsync(k => k.Id == kostId);

        saved.Should().NotBeNull();
        saved!.DeletedAt.Should().BeNull();
        saved.UpdatedAt.Should().Be(restoredAt);
        saved.UpdatedByUserId.Should().Be(restorerId);
    }

    [Test]
    public async Task RestoreAsync_SoftDeletedKostWithRecalculatedDistances_SyncsDistancesCorrectly()
    {
        // Arrange
        var restorer = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "restorer-dist@test.com",
            FullName = "Restorer Dist"
        };
        _context.Users.Add(restorer);
        await _context.SaveChangesAsync();

        var kostId = Guid.NewGuid();
        var officeId = Guid.NewGuid();
        var restorerId = restorer.Id;
        var restoredAt = new DateTime(2026, 11, 16, 10, 0, 0, DateTimeKind.Utc);

        _context.Offices.Add(
            new Office
            {
                Id = officeId,
                Name = "Kantor Salatiga",
                Address = "Jl. Kantor",
                City = "Salatiga",
                Latitude = -7.36m,
                Longitude = 110.51m,
                IsActive = true
            }
        );
        _context.KostProperties.Add(
            new KostProperty
            {
                Id = kostId,
                Name = "Kost dengan Jarak",
                Type = KostType.Male,
                Address = "Jl. Jarak",
                Latitude = -7.35m,
                Longitude = 110.50m,
                ContactNumber = "08123456789",
                DeletedAt = DateTime.UtcNow.AddDays(-1)
            }
        );
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        var recalculatedDistances = new List<KostOfficeDistance>
        {
            new()
            {
                KostId = kostId,
                OfficeId = officeId,
                DistanceMeters = 850,
                UpdatedAt = restoredAt
            }
        };

        // Act
        var restored = await _repository.RestoreAsync(
            kostId,
            restorerId,
            restoredAt,
            recalculatedDistances
        );
        _context.ChangeTracker.Clear();

        // Assert
        restored.Should().BeTrue();
        var saved = await _context
            .KostProperties.Include(k => k.KostOfficeDistances)
            .FirstOrDefaultAsync(k => k.Id == kostId);

        saved.Should().NotBeNull();
        saved!.DeletedAt.Should().BeNull();
        saved
            .KostOfficeDistances.Should()
            .ContainSingle(d => d.OfficeId == officeId && d.DistanceMeters == 850);
    }

    [Test]
    public async Task RestoreAsync_ActiveOrNonExistentKost_ReturnsFalse()
    {
        // Arrange
        var activeId = Guid.NewGuid();
        _context.KostProperties.Add(
            new KostProperty
            {
                Id = activeId,
                Name = "Kost Masih Aktif",
                Type = KostType.Female,
                Address = "Jl. Aktif",
                Latitude = -7.35m,
                Longitude = 110.50m,
                ContactNumber = "08123456789"
            }
        );
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        // Act
        var activeResult = await _repository.RestoreAsync(
            activeId,
            Guid.NewGuid(),
            DateTime.UtcNow
        );
        var missingResult = await _repository.RestoreAsync(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow
        );

        // Assert
        activeResult.Should().BeFalse();
        missingResult.Should().BeFalse();
    }

    [Test]
    public async Task GetByIdIncludingDeletedAsync_SoftDeletedKost_ReturnsKost()
    {
        // Arrange
        var deletedId = Guid.NewGuid();
        _context.KostProperties.Add(
            new KostProperty
            {
                Id = deletedId,
                Name = "Kost Terhapus",
                Type = KostType.Female,
                Address = "Jl. Terhapus",
                Latitude = -7.35m,
                Longitude = 110.50m,
                ContactNumber = "08123456789",
                DeletedAt = DateTime.UtcNow.AddDays(-2)
            }
        );
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        // Act
        var result = await _repository.GetByIdIncludingDeletedAsync(deletedId);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(deletedId);
        result.DeletedAt.Should().NotBeNull();
    }

    [Test]
    public async Task Queries_SoftDeletedKostExists_ExcludesFromAllReadAndUpdateOperations()
    {
        // Arrange
        var deletedKostId = Guid.NewGuid();
        var activeKostId = Guid.NewGuid();
        await _repository.AddAsync(
            new KostProperty
            {
                Id = deletedKostId,
                Name = "Kost Dihapus",
                Type = KostType.Female,
                Address = "Jl. Dihapus",
                Latitude = -7.360000m,
                Longitude = 110.510000m,
                BasePriceMonthly = 900000m,
                ContactNumber = "6281111111111",
                Status = PublicationStatus.Public,
                DeletedAt = DateTime.UtcNow,
                Rooms =
                [
                    new Room
                    {
                        Id = Guid.NewGuid(),
                        KostId = deletedKostId,
                        Name = "Standard",
                        AvailableRooms = 2,
                        PriceMonthly = 900000m
                    }
                ]
            }
        );
        await _repository.AddAsync(
            new KostProperty
            {
                Id = activeKostId,
                Name = "Kost Aktif",
                Type = KostType.Female,
                Address = "Jl. Aktif",
                Latitude = -7.360000m,
                Longitude = 110.510000m,
                BasePriceMonthly = 1000000m,
                ContactNumber = "6281111111112",
                Status = PublicationStatus.Public
            }
        );

        // Act & Assert
        (await _repository.GetByIdAsync(deletedKostId))
            .Should()
            .BeNull();
        (await _repository.GetByIdWithDetailsAsync(deletedKostId)).Should().BeNull();
        (await _repository.HasRoomsAsync(deletedKostId)).Should().BeFalse();
        (
            await _repository.UpdateAsync(
                new KostProperty
                {
                    Id = deletedKostId,
                    Name = "Changed",
                    ContactNumber = "6281111111111"
                },
                recalculatedDistances: null
            )
        ).Should().BeFalse();
        (
            await _repository.UpdateStatusAsync(
                deletedKostId,
                PublicationStatus.Private,
                Guid.NewGuid(),
                DateTime.UtcNow
            )
        )
            .Should()
            .BeFalse();

        var catalog = await _repository.GetPagedAsync(new KostFilterQueryDto());
        catalog.TotalCount.Should().Be(1);
        catalog.Items.Should().ContainSingle().Which.Id.Should().Be(activeKostId);
    }

    [Test]
    public async Task Queries_SoftDeletedRoomOnActiveKost_ExcludesRoomFromDetailsCatalogAndHasRooms()
    {
        // Arrange
        var ac = new Facility
        {
            Name = "AC",
            Category = FacilityCategory.Room,
            IconName = "air-vent"
        };
        _context.Facilities.Add(ac);
        await _context.SaveChangesAsync();

        var kostId = Guid.NewGuid();
        var activeRoomId = Guid.NewGuid();
        var deletedRoomId = Guid.NewGuid();
        await _repository.AddAsync(
            new KostProperty
            {
                Id = kostId,
                Name = "Kost Kamar Soft Delete",
                Type = KostType.Mixed,
                Address = "Jl. Kamar",
                Latitude = -7.360000m,
                Longitude = 110.510000m,
                BasePriceMonthly = 1000000m,
                ContactNumber = "6281111111113",
                Status = PublicationStatus.Public,
                Rooms =
                [
                    new Room
                    {
                        Id = activeRoomId,
                        KostId = kostId,
                        Name = "Standard",
                        AvailableRooms = 2,
                        PriceMonthly = 1000000m
                    },
                    new Room
                    {
                        Id = deletedRoomId,
                        KostId = kostId,
                        Name = "VIP",
                        AvailableRooms = 5,
                        PriceMonthly = 2000000m,
                        DeletedAt = DateTime.UtcNow,
                        RoomFacilities =
                        [
                            new RoomFacility { RoomId = deletedRoomId, FacilityId = ac.Id }
                        ]
                    }
                ]
            }
        );

        // Act & Assert
        var details = await _repository.GetByIdWithDetailsAsync(kostId);
        details.Should().NotBeNull();
        details!.Rooms.Should().ContainSingle().Which.Id.Should().Be(activeRoomId);

        (await _repository.HasRoomsAsync(kostId)).Should().BeTrue();

        var catalog = await _repository.GetPagedAsync(new KostFilterQueryDto());
        catalog.Items.Should().ContainSingle();
        catalog.Items[0].AvailableRooms.Should().Be(2);

        var filteredByDeletedRoomFacility = await _repository.GetPagedAsync(
            new KostFilterQueryDto { FacilityIds = ac.Id.ToString() }
        );
        filteredByDeletedRoomFacility.Items.Should().BeEmpty();

        var activeRoom = await _context.Rooms.SingleAsync(r => r.Id == activeRoomId);
        activeRoom.DeletedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        (await _repository.HasRoomsAsync(kostId)).Should().BeFalse();
    }

    [Test]
    public async Task GetManagedPagedAsync_MixedStatusesAndOwners_ReturnsAllNonDeletedWithOwnerNames()
    {
        // Arrange
        var owner = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "budi@test.com",
            FullName = "Budi Santoso"
        };
        _context.Users.Add(owner);

        var office = new Office
        {
            Id = Guid.NewGuid(),
            Name = "Formulatrix Salatiga",
            Address = "Jl. Soekarno Hatta",
            City = "Salatiga",
            Latitude = -7.366327m,
            Longitude = 110.514347m,
            IsActive = true
        };
        _context.Offices.Add(office);

        var draftUnassigned = new KostProperty
        {
            Id = Guid.NewGuid(),
            OwnerId = null,
            Name = "Kost Draft Alpha",
            Type = KostType.Male,
            Address = "Jl. Alpha 1",
            BasePriceMonthly = 800000m,
            Status = PublicationStatus.Private,
            CreatedAt = DateTime.UtcNow.AddDays(-2)
        };
        var publishedAssigned = new KostProperty
        {
            Id = Guid.NewGuid(),
            OwnerId = owner.Id,
            Name = "Kost Published Beta",
            Type = KostType.Female,
            Address = "Jl. Beta 2",
            Latitude = -7.485552m,
            Longitude = 110.218137m,
            BasePriceMonthly = 1200000m,
            Status = PublicationStatus.Public,
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            Rooms =
            [
                new Room
                {
                    Id = Guid.NewGuid(),
                    Name = "Standard",
                    AvailableRooms = 3,
                    PriceMonthly = 1200000m
                }
            ],
            KostOfficeDistances =
            [
                new KostOfficeDistance
                {
                    OfficeId = office.Id,
                    DistanceMeters = 450,
                    UpdatedAt = DateTime.UtcNow
                }
            ]
        };
        var archivedAssigned = new KostProperty
        {
            Id = Guid.NewGuid(),
            OwnerId = owner.Id,
            Name = "Kost Archived Gamma",
            Type = KostType.Mixed,
            Address = "Jl. Gamma 3",
            BasePriceMonthly = 1500000m,
            Status = PublicationStatus.Private,
            CreatedAt = DateTime.UtcNow
        };
        var deletedKost = new KostProperty
        {
            Id = Guid.NewGuid(),
            OwnerId = owner.Id,
            Name = "Kost Deleted",
            Type = KostType.Mixed,
            Address = "Jl. Deleted 4",
            BasePriceMonthly = 900000m,
            Status = PublicationStatus.Public,
            DeletedAt = DateTime.UtcNow
        };

        _context.KostProperties.AddRange(
            draftUnassigned,
            publishedAssigned,
            archivedAssigned,
            deletedKost
        );
        await _context.SaveChangesAsync();

        // Act
        var allResult = await _repository.GetManagedPagedAsync(new ManageKostFilterQueryDto());
        var searchByOwner = await _repository.GetManagedPagedAsync(
            new ManageKostFilterQueryDto(SearchTerm: "Budi")
        );
        var unassignedOnly = await _repository.GetManagedPagedAsync(
            new ManageKostFilterQueryDto(IsAssigned: false)
        );
        var privateOnly = await _repository.GetManagedPagedAsync(
            new ManageKostFilterQueryDto(Status: PublicationStatus.Private)
        );

        // Assert
        allResult.TotalCount.Should().Be(3);
        allResult
            .Items.Select(i => i.Name)
            .Should()
            .ContainInOrder("Kost Archived Gamma", "Kost Published Beta", "Kost Draft Alpha");

        var betaItem = allResult.Items.Single(i => i.Id == publishedAssigned.Id);
        betaItem.OwnerName.Should().Be("Budi Santoso");
        betaItem.Latitude.Should().Be(-7.485552m);
        betaItem.Longitude.Should().Be(110.218137m);
        betaItem.AvailableRooms.Should().Be(3);
        betaItem.RoomTypeCount.Should().Be(1);
        betaItem.OfficeName.Should().Be("Formulatrix Salatiga");
        betaItem.DistanceToOfficeMeters.Should().Be(450);

        searchByOwner.TotalCount.Should().Be(2);
        unassignedOnly.TotalCount.Should().Be(1);
        unassignedOnly.Items[0].Id.Should().Be(draftUnassigned.Id);
        unassignedOnly.Items[0].OwnerName.Should().BeNull();

        privateOnly.TotalCount.Should().Be(2);
        privateOnly
            .Items.Select(i => i.Id)
            .Should()
            .Contain([draftUnassigned.Id, archivedAssigned.Id]);
    }

    [Test]
    public async Task GetManagedPagedAsync_OwnerIdProvided_ReturnsOnlyKostsOwnedByThatOwner()
    {
        // Arrange
        var ownerA = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "owner.a@test.com",
            FullName = "Owner A"
        };
        var ownerB = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "owner.b@test.com",
            FullName = "Owner B"
        };
        _context.Users.AddRange(ownerA, ownerB);

        var kostA = new KostProperty
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerA.Id,
            Name = "Kost Owner A",
            Type = KostType.Male,
            Address = "Jl. Owner A",
            BasePriceMonthly = 900000m,
            Status = PublicationStatus.Private,
            CreatedAt = DateTime.UtcNow.AddDays(-1)
        };
        var kostB = new KostProperty
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerB.Id,
            Name = "Kost Owner B",
            Type = KostType.Female,
            Address = "Jl. Owner B",
            BasePriceMonthly = 1000000m,
            Status = PublicationStatus.Public,
            CreatedAt = DateTime.UtcNow
        };
        var unassigned = new KostProperty
        {
            Id = Guid.NewGuid(),
            OwnerId = null,
            Name = "Kost Unassigned",
            Type = KostType.Mixed,
            Address = "Jl. Unassigned",
            BasePriceMonthly = 800000m,
            Status = PublicationStatus.Private,
            CreatedAt = DateTime.UtcNow
        };

        _context.KostProperties.AddRange(kostA, kostB, unassigned);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetManagedPagedAsync(
            new ManageKostFilterQueryDto(),
            ownerId: ownerA.Id
        );

        // Assert
        result.TotalCount.Should().Be(1);
        result.Items.Should().ContainSingle().Which.Id.Should().Be(kostA.Id);
    }

    [Test]
    public async Task GetManageSummaryAsync_WithoutOwnerFilter_ReturnsSystemWideSummary()
    {
        // Arrange
        var owner = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "summary-owner@test.com",
            FullName = "Owner Satu"
        };
        _context.Users.Add(owner);

        var draftUnassigned = new KostProperty
        {
            Id = Guid.NewGuid(),
            Name = "Kost Alpha",
            Type = KostType.Mixed,
            Address = "Jl. Alpha",
            BasePriceMonthly = 1000000m,
            Status = PublicationStatus.Private,
            OwnerId = null,
            Rooms = new List<Room>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Room 1",
                    AvailableRooms = 2,
                    PriceMonthly = 1000000m
                }
            }
        };

        var publishedAssigned = new KostProperty
        {
            Id = Guid.NewGuid(),
            OwnerId = owner.Id,
            Name = "Kost Beta",
            Type = KostType.Male,
            Address = "Jl. Beta",
            BasePriceMonthly = 1200000m,
            Status = PublicationStatus.Public,
            Rooms = new List<Room>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Room 2",
                    AvailableRooms = 3,
                    PriceMonthly = 1200000m
                }
            }
        };

        var archivedAssigned = new KostProperty
        {
            Id = Guid.NewGuid(),
            OwnerId = owner.Id,
            Name = "Kost Gamma",
            Type = KostType.Female,
            Address = "Jl. Gamma",
            BasePriceMonthly = 800000m,
            Status = PublicationStatus.Private
        };

        var deletedKost = new KostProperty
        {
            Id = Guid.NewGuid(),
            OwnerId = owner.Id,
            Name = "Kost Deleted",
            Type = KostType.Mixed,
            Address = "Jl. Deleted",
            BasePriceMonthly = 900000m,
            Status = PublicationStatus.Public,
            DeletedAt = DateTime.UtcNow
        };

        _context.KostProperties.AddRange(
            draftUnassigned,
            publishedAssigned,
            archivedAssigned,
            deletedKost
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetManageSummaryAsync();

        // Assert
        result.TotalKosts.Should().Be(3);
        result.PublicCount.Should().Be(1);
        result.PrivateCount.Should().Be(2);
        result.UnassignedCount.Should().Be(1);
        result.TotalRooms.Should().Be(2);
        result.AvailableRooms.Should().Be(5);
    }

    [Test]
    public async Task GetManageSummaryAsync_WithOwnerFilter_ReturnsOwnerSpecificSummaryOnly()
    {
        // Arrange
        var owner1 = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "owner1@test.com",
            FullName = "Owner 1"
        };
        var owner2 = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "owner2@test.com",
            FullName = "Owner 2"
        };
        _context.Users.AddRange(owner1, owner2);

        var kost1 = new KostProperty
        {
            Id = Guid.NewGuid(),
            OwnerId = owner1.Id,
            Name = "Kost Owner 1",
            Type = KostType.Mixed,
            Address = "Jl. One",
            BasePriceMonthly = 1000000m,
            Status = PublicationStatus.Public,
            Rooms = new List<Room>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Room 1",
                    AvailableRooms = 4,
                    PriceMonthly = 1000000m
                }
            }
        };

        var kost2 = new KostProperty
        {
            Id = Guid.NewGuid(),
            OwnerId = owner2.Id,
            Name = "Kost Owner 2",
            Type = KostType.Mixed,
            Address = "Jl. Two",
            BasePriceMonthly = 1000000m,
            Status = PublicationStatus.Private,
            Rooms = new List<Room>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Room 2",
                    AvailableRooms = 1,
                    PriceMonthly = 1000000m
                }
            }
        };

        _context.KostProperties.AddRange(kost1, kost2);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetManageSummaryAsync(ownerId: owner1.Id);

        // Assert
        result.TotalKosts.Should().Be(1);
        result.PublicCount.Should().Be(1);
        result.PrivateCount.Should().Be(0);
        result.UnassignedCount.Should().Be(0);
        result.TotalRooms.Should().Be(1);
        result.AvailableRooms.Should().Be(4);
    }

    [Test]
    public async Task GetManageSummaryAsync_EmptyDatabase_ReturnsAllZeros()
    {
        // Act
        var result = await _repository.GetManageSummaryAsync();

        // Assert
        result.TotalKosts.Should().Be(0);
        result.PublicCount.Should().Be(0);
        result.PrivateCount.Should().Be(0);
        result.UnassignedCount.Should().Be(0);
        result.TotalRooms.Should().Be(0);
        result.AvailableRooms.Should().Be(0);
    }

    [Test]
    public async Task GetFeaturedAsync_ActiveOffices_ReturnsNearestAvailableThreePerOffice()
    {
        // Arrange
        var salatiga = new Office
        {
            Id = Guid.NewGuid(),
            Name = "FMLX Salatiga",
            Address = "Salatiga",
            City = "Salatiga",
            Latitude = -7.36m,
            Longitude = 110.51m
        };
        var bandung = new Office
        {
            Id = Guid.NewGuid(),
            Name = "FMLX Bandung",
            Address = "Bandung",
            City = "Bandung",
            Latitude = -6.89m,
            Longitude = 107.58m
        };
        var inactive = new Office
        {
            Id = Guid.NewGuid(),
            Name = "FMLX Semarang",
            Address = "Semarang",
            City = "Semarang",
            Latitude = -6.96m,
            Longitude = 110.33m,
            IsActive = false
        };
        var wifi = new Facility { Id = 1, Name = "Wi-Fi", Category = FacilityCategory.Shared };
        _context.AddRange(salatiga, bandung, inactive, wifi);
        await _context.SaveChangesAsync();

        var now = DateTime.UtcNow;
        foreach (var (name, distance) in OrderedKostNames.Select(
                     (name, index) => (name, distance: (index + 1) * 100)
                 ))
        {
            var kostId = Guid.NewGuid();
            await _repository.AddAsync(
                new KostProperty
                {
                    Id = kostId,
                    Name = name,
                    Status = PublicationStatus.Public,
                    ContactNumber = "6281234567890",
                    Rooms =
                    [
                        new Room
                        {
                            Id = Guid.NewGuid(),
                            KostId = kostId,
                            Name = "Standard",
                            AvailableRooms = 1,
                            PriceMonthly = 1000000m,
                            CreatedAt = now
                        }
                    ],
                    KostFacilities = [new KostFacility { KostId = kostId, FacilityId = wifi.Id }],
                    KostOfficeDistances =
                    [
                        new KostOfficeDistance
                        {
                            KostId = kostId,
                            OfficeId = salatiga.Id,
                            DistanceMeters = distance
                        }
                    ]
                }
            );
        }

        // Act
        var result = await _repository.GetFeaturedAsync();

        // Assert
        result.Should().HaveCount(2);
        var salatigaGroup = result.Single(g => g.OfficeId == salatiga.Id);
        salatigaGroup.Kosts.Select(k => k.Name).Should().Equal("Nearest", "Second", "Third");
        salatigaGroup.Kosts[0].DistanceToOfficeMeters.Should().Be(100);
        salatigaGroup.Kosts[0].Facilities.Should().ContainSingle().Which.Should().Be("Wi-Fi");
        salatigaGroup.Kosts[0].ContactNumber.Should().Be("6281234567890");
        result.Single(g => g.OfficeId == bandung.Id).Kosts.Should().BeEmpty();
    }

    [Test]
    public async Task UpdateHrRecommendationAsync_ExistingKost_UpdatesFlagAuditFieldsAndRotatesStamp()
    {
        // Arrange
        var modifier = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "recommendation-modifier@test.com",
            FullName = "Recommendation Modifier"
        };
        _context.Users.Add(modifier);
        await _context.SaveChangesAsync();

        var kostId = Guid.NewGuid();
        await _repository.AddAsync(
            new KostProperty
            {
                Id = kostId,
                Name = "Kost Recommendation",
                Type = KostType.Mixed,
                Address = "Jl. Recommendation",
                Latitude = -7.360000m,
                Longitude = 110.510000m,
                ContactNumber = "6281111111111",
                Status = PublicationStatus.Private,
                IsRecommended = false
            }
        );

        var originalStamp = (await _repository.GetByIdAsync(kostId))!.ConcurrencyStamp;
        _context.ChangeTracker.Clear();
        var updatedAt = new DateTime(2026, 12, 2, 10, 0, 0, DateTimeKind.Utc);

        // Act
        var updated = await _repository.UpdateHrRecommendationAsync(
            kostId,
            true,
            modifier.Id,
            updatedAt,
            CancellationToken.None
        );
        var loaded = await _repository.GetByIdAsync(kostId);

        // Assert
        updated.Should().BeTrue();
        loaded.Should().NotBeNull();
        loaded!.IsRecommended.Should().BeTrue();
        loaded.UpdatedByUserId.Should().Be(modifier.Id);
        loaded.UpdatedAt.Should().Be(updatedAt);
        loaded.ConcurrencyStamp.Should().NotBeNullOrWhiteSpace();
        loaded.ConcurrencyStamp.Should().NotBe(originalStamp);
    }

    [Test]
    public async Task UpdateHrRecommendationAsync_FalseFlag_ClearsRecommendation()
    {
        // Arrange
        var modifier = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "recommendation-clearer@test.com",
            FullName = "Recommendation Clearer"
        };
        _context.Users.Add(modifier);
        await _context.SaveChangesAsync();

        var kostId = Guid.NewGuid();
        await _repository.AddAsync(
            new KostProperty
            {
                Id = kostId,
                Name = "Kost Clear Recommendation",
                Type = KostType.Male,
                Address = "Jl. Clear Recommendation",
                Latitude = -7.360000m,
                Longitude = 110.510000m,
                ContactNumber = "6281111111111",
                Status = PublicationStatus.Private,
                IsRecommended = true
            }
        );

        _context.ChangeTracker.Clear();

        // Act
        var updated = await _repository.UpdateHrRecommendationAsync(
            kostId,
            false,
            modifier.Id,
            DateTime.UtcNow,
            CancellationToken.None
        );
        var loaded = await _repository.GetByIdAsync(kostId);

        // Assert
        updated.Should().BeTrue();
        loaded!.IsRecommended.Should().BeFalse();
    }

    [Test]
    public async Task UpdateHrRecommendationAsync_NonExistentId_ReturnsFalse()
    {
        // Act
        var updated = await _repository.UpdateHrRecommendationAsync(
            Guid.NewGuid(),
            true,
            Guid.NewGuid(),
            DateTime.UtcNow,
            CancellationToken.None
        );

        // Assert
        updated.Should().BeFalse();
    }

    [Test]
    public async Task UpdateHrRecommendationAsync_CancelledToken_ThrowsOperationCanceledException()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        await _repository.AddAsync(
            new KostProperty
            {
                Id = kostId,
                Name = "Kost Cancelled",
                Type = KostType.Female,
                Address = "Jl. Cancelled",
                Latitude = -7.360000m,
                Longitude = 110.510000m,
                ContactNumber = "6281111111111"
            }
        );

        _context.ChangeTracker.Clear();
        using var cancellationTokenSource = new CancellationTokenSource();
        var token = cancellationTokenSource.Token;
        await cancellationTokenSource.CancelAsync();

        // Act
        var act = () => _repository.UpdateHrRecommendationAsync(
            kostId,
            true,
            Guid.NewGuid(),
            DateTime.UtcNow,
            token
        );

        // Assert
        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    [Test]
    public async Task UpdateHrRecommendationAsync_SaveChangesThrowsConcurrencyException_WrapsInConcurrencyConflictException()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        await _repository.AddAsync(
            new KostProperty
            {
                Id = kostId,
                Name = "Kost Conflicting Recommendation",
                Type = KostType.Mixed,
                Address = "Jl. Conflicting",
                Latitude = -7.360000m,
                Longitude = 110.510000m,
                ContactNumber = "6281111111111"
            }
        );

        _context.ChangeTracker.Clear();

        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;
        await using var failingContext = new ConcurrencyFailingDbContext(options);
        var repository = new KostRepository(failingContext);

        // Act
        var act = () => repository.UpdateHrRecommendationAsync(
            kostId,
            true,
            Guid.NewGuid(),
            DateTime.UtcNow,
            CancellationToken.None
        );

        // Assert
        await act.Should()
            .ThrowAsync<ConcurrencyConflictException>()
            .WithMessage("*modified by another user*");
    }

    private sealed class ConcurrencyFailingDbContext(DbContextOptions<AppDbContext> options)
        : AppDbContext(options)
    {
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            throw new DbUpdateConcurrencyException("Simulated concurrency conflict.");
        }
    }
}
