using System.Net;
using System.Net.Http.Headers;
using FluentAssertions;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Files;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Models;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Persistence.Seeders;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace KostFinder.Tests.Infrastructure.Persistence.Seeders;

[TestFixture]
public class KostDataSeederTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private KostDataSeeder _seeder = null!;
    private FacilityDataSeeder _facilitySeeder = null!;
    private OfficeDataSeeder _officeSeeder = null!;
    private Mock<IFileStorageService> _fileStorageServiceMock = null!;
    private HttpClient _httpClient = null!;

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

        _fileStorageServiceMock = new Mock<IFileStorageService>();
        _fileStorageServiceMock
            .Setup(service => service.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => ServiceResult<StoredFileDto>.Success(CreateStoredFile()));
        _fileStorageServiceMock
            .Setup(service => service.PromoteTempImagesAsync(
                It.IsAny<string>(),
                It.IsAny<IReadOnlyList<ImagePathPairDto>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((string _, IReadOnlyList<ImagePathPairDto> images, CancellationToken _) =>
                ServiceResult<IReadOnlyList<ImagePathPairDto>>.Success(PromoteToPermanent(images)));

        _httpClient = new HttpClient(new StubSeedImageHandler());

        _facilitySeeder = new FacilityDataSeeder(_context, NullLogger<FacilityDataSeeder>.Instance);
        _officeSeeder = new OfficeDataSeeder(_context, NullLogger<OfficeDataSeeder>.Instance);
        _seeder = new KostDataSeeder(
            _context,
            _fileStorageServiceMock.Object,
            _httpClient,
            NullLogger<KostDataSeeder>.Instance);
    }

    [TearDown]
    public void TearDown()
    {
        _httpClient.Dispose();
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

    [Test]
    public async Task SeedAsync_DefaultKosts_UploadsEverySeedPhotoAndStoresOnlyLocalImagePaths()
    {
        // Act
        await _seeder.SeedAsync();

        // Assert
        // Each distinct Unsplash photo is uploaded once, even though two of them are reused by several kosts.
        _fileStorageServiceMock.Verify(
            service => service.SaveFileAsync(
                It.Is<FileUploadRequest>(request => request.Category == "kosts"),
                It.IsAny<CancellationToken>()),
            Times.Exactly(6));

        var images = await _context.KostImages.ToListAsync();
        images.Should().HaveCount(8);
        images.Should().AllSatisfy(image =>
        {
            image.ImagePath.Should().StartWith("/images/kosts/");
            image.ThumbnailPath.Should().StartWith("/images/kosts/");
        });
    }

    [Test]
    public async Task SeedAsync_ExistingExternalImagePaths_MovesThemIntoLocalStorage()
    {
        // Arrange
        var legacyKost = new KostProperty
        {
            Id = Guid.NewGuid(),
            Name = "Kost Legacy Eksternal",
            Description = "Kost yang gambarnya masih menunjuk ke sumber luar.",
            Type = KostType.Mixed,
            Address = "Jl. Lama No. 1, Salatiga",
            Latitude = -7.35m,
            Longitude = 110.51m,
            GmapsUrl = "https://maps.google.com/?q=-7.35,110.51",
            BasePriceMonthly = 900000m,
            ContactName = "Pemilik Lama",
            ContactNumber = "081200000000",
            Status = PublicationStatus.Public,
            Images =
            {
                new KostImage
                {
                    Id = Guid.NewGuid(),
                    ImagePath = "https://images.unsplash.com/photo-1522771739844-6a9f6d5f14af?auto=format&fit=crop&w=800&q=80",
                    ThumbnailPath = "https://images.unsplash.com/photo-1522771739844-6a9f6d5f14af?auto=format&fit=crop&w=300&q=80",
                    Caption = "Foto Lama",
                    DisplayOrder = 0
                }
            }
        };
        await _context.KostProperties.AddAsync(legacyKost);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        // Act
        await _seeder.SeedAsync();

        // Assert
        var migratedImage = await _context.KostImages
            .IgnoreQueryFilters()
            .SingleAsync(image => image.KostId == legacyKost.Id);

        migratedImage.ImagePath.Should().StartWith("/images/kosts/");
        migratedImage.ThumbnailPath.Should().StartWith("/images/kosts/");
    }

    private static StoredFileDto CreateStoredFile()
    {
        var imageName = $"{Guid.NewGuid():N}.webp";
        var thumbnailName = $"{Path.GetFileNameWithoutExtension(imageName)}_thumb.webp";

        return new StoredFileDto(
            $"/images/temp/kosts/{imageName}",
            imageName,
            1024,
            $"/images/temp/kosts/{thumbnailName}",
            thumbnailName,
            128);
    }

    private static IReadOnlyList<ImagePathPairDto> PromoteToPermanent(IReadOnlyList<ImagePathPairDto> images) =>
        images
            .Select(image => new ImagePathPairDto(
                image.ImagePath.Replace("/images/temp/kosts/", "/images/kosts/", StringComparison.Ordinal),
                image.ThumbnailPath.Replace("/images/temp/kosts/", "/images/kosts/", StringComparison.Ordinal)))
            .ToList();

    private sealed class StubSeedImageHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var content = new ByteArrayContent("seed-image"u8.ToArray());
            content.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = content });
        }
    }
}
