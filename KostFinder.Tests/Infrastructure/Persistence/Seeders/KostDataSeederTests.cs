using FluentAssertions;
using KostFinder.Domain.Enums;
using KostFinder.Infrastructure.Models;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Persistence.Seeders;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace KostFinder.Tests.Infrastructure.Persistence.Seeders;

[TestFixture]
public class KostDataSeederTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private KostDataSeeder _seeder = null!;
    private FacilityDataSeeder _facilitySeeder = null!;
    private OfficeDataSeeder _officeSeeder = null!;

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

        _facilitySeeder = new FacilityDataSeeder(_context, NullLogger<FacilityDataSeeder>.Instance);
        _officeSeeder = new OfficeDataSeeder(_context, NullLogger<OfficeDataSeeder>.Instance);
        _seeder = new KostDataSeeder(_context, NullLogger<KostDataSeeder>.Instance);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    [Test]
    public async Task SeedAsync_EmptyDatabaseWithPrerequisites_SeedsExpectedKostPropertiesWithRoomsAndDistances()
    {
        // Arrange
        await _facilitySeeder.SeedAsync();
        await _officeSeeder.SeedAsync();

        var kostOwner = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "kostowner@kostfinder.com",
            UserName = "kostowner@kostfinder.com",
            NormalizedEmail = "KOSTOWNER@KOSTFINDER.COM",
            NormalizedUserName = "KOSTOWNER@KOSTFINDER.COM",
            FullName = "Kost Owner Demo"
        };
        var admin = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "admin@kostfinder.com",
            UserName = "admin@kostfinder.com",
            NormalizedEmail = "ADMIN@KOSTFINDER.COM",
            NormalizedUserName = "ADMIN@KOSTFINDER.COM",
            FullName = "System Administrator"
        };
        _context.Users.AddRange(kostOwner, admin);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        // Act
        await _seeder.SeedAsync();

        // Assert
        var kosts = await _context.KostProperties
            .Include(k => k.Rooms)
                .ThenInclude(r => r.RoomFacilities)
                    .ThenInclude(rf => rf.Facility)
            .Include(k => k.Images)
            .Include(k => k.KostFacilities)
                .ThenInclude(kf => kf.Facility)
            .Include(k => k.KostOfficeDistances)
            .OrderBy(k => k.Name)
            .ToListAsync();

        kosts.Should().HaveCount(7);

        var asri = kosts.Single(k => k.Name == "Kost Griya Formulatrix Asri");
        asri.OwnerId.Should().Be(kostOwner.Id);
        asri.Status.Should().Be(PublicationStatus.Public);
        asri.Type.Should().Be(KostType.Mixed);
        asri.Description.Should().NotBeNullOrWhiteSpace();
        asri.Rooms.Should().HaveCount(2);
        asri.Images.Should().HaveCount(2);
        asri.KostFacilities.Should().NotBeEmpty();
        asri.KostFacilities.Should().AllSatisfy(kf =>
            kf.Facility!.Category.Should().NotBe(FacilityCategory.Room));
        asri.KostOfficeDistances.Should().HaveCount(4);

        var draft = kosts.Single(k => k.Name == "Kost Cebongan Indah Private");
        draft.OwnerId.Should().BeNull();
        draft.Status.Should().Be(PublicationStatus.Private);
        draft.Description.Should().NotBeNullOrWhiteSpace();
        draft.Rooms.Should().HaveCount(1);
        draft.KostOfficeDistances.Should().HaveCount(4);

        var archived = kosts.Single(k => k.Name == "Kost Lawas Cebongan Nonaktif");
        archived.Status.Should().Be(PublicationStatus.Private);
        archived.OwnerId.Should().Be(kostOwner.Id);
        archived.Description.Should().NotBeNullOrWhiteSpace();

        // Check kost facilities across all kosts
        kosts.Should().AllSatisfy(k =>
        {
            k.Description.Should().NotBeNullOrWhiteSpace();
            k.KostFacilities.Should().AllSatisfy(kf =>
                kf.Facility!.Category.Should().NotBe(FacilityCategory.Room));
        });

        // Check room facilities and descriptions
        var allRooms = kosts.SelectMany(k => k.Rooms).ToList();
        allRooms.Should().NotBeEmpty();
        allRooms.SelectMany(r => r.RoomFacilities).Should().NotBeEmpty();
        allRooms.SelectMany(r => r.RoomFacilities).Should().AllSatisfy(rf =>
            rf.Facility!.Category.Should().Be(FacilityCategory.Room));

        // Both rooms with description and rooms without description exist
        allRooms.Should().Contain(r => !string.IsNullOrEmpty(r.Description));
        allRooms.Should().Contain(r => string.IsNullOrEmpty(r.Description));
    }

    [Test]
    public async Task SeedAsync_AlreadySeeded_DoesNotDuplicateKostProperties()
    {
        // Arrange
        await _facilitySeeder.SeedAsync();
        await _officeSeeder.SeedAsync();
        await _seeder.SeedAsync();

        // Act
        await _seeder.SeedAsync();

        // Assert
        var count = await _context.KostProperties.CountAsync();
        count.Should().Be(7);
    }

    [Test]
    public async Task SeedAsync_SoftDeletedDefaultKostExists_DoesNotReseedDeletedKost()
    {
        // Arrange
        await _facilitySeeder.SeedAsync();
        await _officeSeeder.SeedAsync();
        await _seeder.SeedAsync();

        var kostToDelete = await _context.KostProperties
            .FirstAsync(k => k.Name == "Kost Lawas Cebongan Nonaktif");
        kostToDelete.DeletedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        // Act
        await _seeder.SeedAsync();

        // Assert
        var activeCount = await _context.KostProperties.CountAsync();
        var totalCount = await _context.KostProperties.IgnoreQueryFilters().CountAsync();
        activeCount.Should().Be(6);
        totalCount.Should().Be(7);
    }

    [Test]
    public async Task SeedAsync_NoOfficesOrFacilitiesInDb_SeedsKostsGracefullyWithoutDistances()
    {
        // Act
        await _seeder.SeedAsync();

        // Assert
        var kosts = await _context.KostProperties
            .Include(k => k.Rooms)
                .ThenInclude(r => r.RoomFacilities)
            .Include(k => k.Images)
            .Include(k => k.KostFacilities)
            .Include(k => k.KostOfficeDistances)
            .ToListAsync();

        kosts.Should().HaveCount(7);
        kosts.Should().AllSatisfy(k =>
        {
            k.KostOfficeDistances.Should().BeEmpty();
            k.KostFacilities.Should().BeEmpty();
            k.Rooms.Should().NotBeEmpty();
            k.Rooms.SelectMany(r => r.RoomFacilities).Should().BeEmpty();
            k.Images.Should().NotBeEmpty();
        });
    }
}
