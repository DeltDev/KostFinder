using FluentAssertions;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Files;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Models;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Persistence.Seeders;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace KostFinder.Tests.Infrastructure.Persistence.Seeders;

[TestFixture]
public class JsonDataSeederTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private JsonDataSeeder _seeder = null!;
    private string _seedRoot = null!;
    private ApplicationUser _user = null!;
    private Mock<IFileStorageService> _fileStorageMock = null!;
    private readonly List<FileUploadRequest> _savedRequests = [];

    [SetUp]
    public void SetUp()
    {
        _savedRequests.Clear();
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;
        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();

        _user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "user@kostfinder.com",
            UserName = "user@kostfinder.com",
            NormalizedEmail = "USER@KOSTFINDER.COM",
            NormalizedUserName = "USER@KOSTFINDER.COM",
            FullName = "Normal User Demo"
        };
        _context.Users.Add(_user);
        _context.SaveChanges();

        new FacilityDataSeeder(_context, NullLogger<FacilityDataSeeder>.Instance).SeedAsync().GetAwaiter().GetResult();

        var userManagerMock = new Mock<UserManager<ApplicationUser>>(
            new Mock<IUserStore<ApplicationUser>>().Object, null!, null!, null!, null!, null!, null!, null!, null!
        );
        userManagerMock.Setup(manager => manager.FindByEmailAsync(It.IsAny<string>())).ReturnsAsync(_user);
        userManagerMock.Setup(manager => manager.IsInRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
            .ReturnsAsync(true);

        var roleManagerMock = new Mock<RoleManager<IdentityRole<Guid>>>(
            new Mock<IRoleStore<IdentityRole<Guid>>>().Object, null!, null!, null!, null!
        );
        roleManagerMock.Setup(manager => manager.RoleExistsAsync(It.IsAny<string>())).ReturnsAsync(true);

        _fileStorageMock = new Mock<IFileStorageService>();
        _fileStorageMock
            .Setup(service => service.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .Callback<FileUploadRequest, CancellationToken>((request, _) => _savedRequests.Add(request))
            .ReturnsAsync(() => ServiceResult<StoredFileDto>.Success(new StoredFileDto(
                "/images/temp/kosts/x.webp", "x.webp", 1,
                "/images/temp/kosts/x_thumb.webp", "x_thumb.webp", 1)));
        _fileStorageMock
            .Setup(service => service.PromoteTempImagesAsync(
                It.IsAny<string>(), It.IsAny<IReadOnlyList<ImagePathPairDto>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string _, IReadOnlyList<ImagePathPairDto> images, CancellationToken _) =>
                ServiceResult<IReadOnlyList<ImagePathPairDto>>.Success(images
                    .Select(image => new ImagePathPairDto(
                        image.ImagePath.Replace("/temp/", "/"),
                        image.ThumbnailPath.Replace("/temp/", "/")))
                    .ToList()));

        _seeder = new JsonDataSeeder(
            _context,
            userManagerMock.Object,
            roleManagerMock.Object,
            _fileStorageMock.Object,
            new HttpClient(),
            NullLogger<JsonDataSeeder>.Instance
        );

        _seedRoot = Path.Combine(Path.GetTempPath(), $"kostfinder-json-seed-{Guid.NewGuid()}");
        Directory.CreateDirectory(_seedRoot);
        File.WriteAllBytes(
            Path.Combine(_seedRoot, "mislabelled.jpg"),
            Convert.FromBase64String(
                "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8DwHwAFAAH/q842iQAAAABJRU5ErkJggg=="
            )
        );
        File.WriteAllText(Path.Combine(_seedRoot, "Users.json"), """
            {
              "users": [
                { "email": "user@kostfinder.com", "password": "User@123456", "fullName": "Normal User Demo", "role": "User" }
              ]
            }
            """);
        File.WriteAllText(Path.Combine(_seedRoot, "CuratedKosts.json"), """
            {
              "kosts": [
                {
                  "ownerEmail": "user@kostfinder.com",
                  "name": "JSON Test Kost",
                  "description": "Seeded from JSON.",
                  "type": "Mixed",
                  "address": "Jl. Test No. 1",
                  "latitude": -7.3,
                  "longitude": 110.5,
                  "gmapsUrl": "https://www.google.com/maps/place/test/data=!1s0x1:0x2!3d-7.3!4d110.5",
                  "contactName": "Test Owner",
                  "contactNumber": "08123456789",
                  "status": "Public",
                  "facilityNames": ["Wi-Fi"],
                  "images": [
                    { "path": "mislabelled.jpg", "caption": "PNG bytes in a jpg file", "displayOrder": 0 }
                  ],
                  "rooms": [
                    {
                      "name": "Test Room",
                      "availableRooms": 2,
                      "priceMonthly": 750000,
                      "length": 3,
                      "width": 3,
                      "description": "Room from JSON.",
                      "facilityNames": ["Kasur"],
                      "images": []
                    }
                  ]
                }
              ]
            }
            """);
        File.WriteAllText(Path.Combine(_seedRoot, "DiscoveredKosts.json"), """{ "kosts": [] }""");
        File.WriteAllText(Path.Combine(_seedRoot, "Reviews.json"), """
            {
              "reviews": [
                {
                  "kostName": "JSON Test Kost",
                  "authorEmail": "user@kostfinder.com",
                  "rating": 5,
                  "cleanlinessRating": 5,
                  "safetyRating": 4,
                  "comment": "Nice place.",
                  "images": []
                }
              ]
            }
            """);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
        Directory.Delete(_seedRoot, recursive: true);
    }

    [Test]
    public async Task SeedAsync_JsonFilesWithKostAndReview_SeedsAllRelatedData()
    {
        // Act
        await _seeder.SeedAsync(_seedRoot);

        // Assert
        var kost = await _context.KostProperties.Include(k => k.Rooms).SingleAsync();
        kost.Name.Should().Be("JSON Test Kost");
        kost.OwnerId.Should().Be(_user.Id);
        kost.ContactNumber.Should().Be("628123456789");
        kost.BasePriceMonthly.Should().Be(750000m);
        kost.Rooms.Should().ContainSingle().Which.Name.Should().Be("Test Room");
        (await _context.KostFacilities.CountAsync()).Should().Be(1);
        (await _context.RoomFacilities.CountAsync()).Should().Be(1);
        (await _context.Reviews.CountAsync()).Should().Be(1);
    }

    [Test]
    public async Task SeedAsync_JsonFilesSeededTwice_DoesNotDuplicateData()
    {
        // Act
        await _seeder.SeedAsync(_seedRoot);
        await _seeder.SeedAsync(_seedRoot);

        // Assert
        (await _context.KostProperties.CountAsync()).Should().Be(1);
        (await _context.Rooms.CountAsync()).Should().Be(1);
        (await _context.Reviews.CountAsync()).Should().Be(1);
    }

    [Test]
    public async Task SeedAsync_PngBytesWithJpgExtension_UsesDetectedPngContentType()
    {
        // Act
        await _seeder.SeedAsync(_seedRoot);

        // Assert
        _savedRequests.Should().ContainSingle();
        _savedRequests[0].ContentType.Should().Be("image/png");
        _savedRequests[0].OriginalFileName.Should().EndWith(".png");
    }

    [Test]
    public void Resolve_ConfiguredRootRelativeToSolutionRoot_ReturnsSiblingDirectory()
    {
        // Arrange
        var solutionRoot = Path.Combine(Path.GetTempPath(), $"kostfinder-seed-root-{Guid.NewGuid()}");
        var contentRoot = Path.Combine(solutionRoot, "KostFinder.API");
        var configured = Path.Combine("KostFinder.Infrastructure", "Persistence", "Seeders");
        var expected = Path.Combine(solutionRoot, configured);
        Directory.CreateDirectory(contentRoot);
        Directory.CreateDirectory(expected);

        try
        {
            // Act
            var result = SeedRootResolver.Resolve(configured, contentRoot);

            // Assert
            result.Should().Be(Path.GetFullPath(expected));
        }
        finally
        {
            Directory.Delete(solutionRoot, recursive: true);
        }
    }

    [Test]
    public void Resolve_ConfiguredRootExistsUnderContentRoot_ReturnsDirectPath()
    {
        // Arrange
        var contentRoot = Path.Combine(Path.GetTempPath(), $"kostfinder-seed-root-{Guid.NewGuid()}");
        var expected = Path.Combine(contentRoot, "SeedAssets");
        Directory.CreateDirectory(expected);

        try
        {
            // Act
            var result = SeedRootResolver.Resolve("SeedAssets", contentRoot);

            // Assert
            result.Should().Be(Path.GetFullPath(expected));
        }
        finally
        {
            Directory.Delete(contentRoot, recursive: true);
        }
    }
}
