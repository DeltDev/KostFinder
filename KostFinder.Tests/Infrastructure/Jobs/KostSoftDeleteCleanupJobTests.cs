using FluentAssertions;
using KostFinder.Application.Common.Result;
using KostFinder.Application.Configurations;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Jobs;
using KostFinder.Infrastructure.Models;
using KostFinder.Tests.Support;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace KostFinder.Tests.Infrastructure.Jobs;

[TestFixture]
public class KostSoftDeleteCleanupJobTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private Mock<IFileStorageService> _fileStorageServiceMock = null!;
    private Mock<ILogger<KostSoftDeleteCleanupJob>> _loggerMock = null!;
    private SoftDeleteCleanupOptions _options = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var dbOptions = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new AppDbContext(dbOptions);
        _context.Database.EnsureCreated();

        _fileStorageServiceMock = new Mock<IFileStorageService>();
        _fileStorageServiceMock
            .Setup(s => s.DeleteStoredFilesAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<int>.Success(2));

        _loggerMock = new Mock<ILogger<KostSoftDeleteCleanupJob>>();
        _options = new SoftDeleteCleanupOptions
        {
            Kost = new FeatureCleanupOptions
            {
                RetentionDays = 30,
                BatchSize = 50,
                DeletePhysicalFiles = true
            }
        };
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    [Test]
    public async Task ExecuteAsync_ExpiredKostsExist_DeletesKostsAndCallsFileStorageService()
    {
        // Arrange
        var expiredKost = new KostProperty
        {
            Id = Guid.NewGuid(),
            Name = "Expired Kost",
            Description = "Desc",
            Address = "Address",
            ContactName = "Owner",
            ContactNumber = "08123456789",
            Type = KostType.Mixed,
            DeletedAt = DateTime.UtcNow.AddDays(-31),
            Images = new List<KostImage>
            {
                new() { Id = Guid.NewGuid(), ImagePath = "/images/kosts/expired.webp", ThumbnailPath = "/images/kosts/expired_thumb.webp" }
            }
        };
        _context.KostProperties.Add(expiredKost);
        await _context.SaveChangesAsync();

        var job = new KostSoftDeleteCleanupJob(
            _context,
            _fileStorageServiceMock.Object,
            Options.Create(_options),
            _loggerMock.Object);

        // Act
        var result = await job.ExecuteAsync(CancellationToken.None);

        // Assert
        result.Should().Be(1);

        var remainingKosts = await _context.KostProperties.IgnoreQueryFilters().ToListAsync();
        remainingKosts.Should().BeEmpty();

        _fileStorageServiceMock.Verify(s => s.DeleteStoredFilesAsync(
            It.Is<IEnumerable<string>>(paths => paths.Contains("/images/kosts/expired.webp")),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_KostDeletionSaveFails_DoesNotDeletePhysicalFiles()
    {
        // Arrange
        var expiredKost = new KostProperty
        {
            Id = Guid.NewGuid(),
            Name = "Expired Kost",
            Description = "Desc",
            Address = "Address",
            ContactName = "Owner",
            ContactNumber = "08123456789",
            Type = KostType.Mixed,
            DeletedAt = DateTime.UtcNow.AddDays(-31),
            Images = new List<KostImage>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    ImagePath = "/images/kosts/expired.webp",
                    ThumbnailPath = "/images/kosts/expired_thumb.webp"
                }
            }
        };
        _context.KostProperties.Add(expiredKost);
        await _context.SaveChangesAsync();

        await using var failingContext = new AppDbContext(
            new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .AddInterceptors(new FailOnSaveInterceptor(typeof(KostProperty)))
                .Options);

        var job = new KostSoftDeleteCleanupJob(
            failingContext,
            _fileStorageServiceMock.Object,
            Options.Create(_options),
            _loggerMock.Object);

        // Act
        var act = () => job.ExecuteAsync(CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SimulatedDatabaseFailureException>();

        // The rows are still in the database, so deleting the files first would leave the row pointing at
        // nothing and lose the photos even though the purge never happened.
        _fileStorageServiceMock.Verify(
            s => s.DeleteStoredFilesAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task ExecuteAsync_KostsWithinRetention_DoesNotDeleteKosts()
    {
        // Arrange
        var recentDeletedKost = new KostProperty
        {
            Id = Guid.NewGuid(),
            Name = "Recently Deleted Kost",
            Description = "Desc",
            Address = "Address",
            ContactName = "Owner",
            ContactNumber = "08123456789",
            Type = KostType.Mixed,
            DeletedAt = DateTime.UtcNow.AddDays(-10) // within 30 days
        };
        _context.KostProperties.Add(recentDeletedKost);
        await _context.SaveChangesAsync();

        var job = new KostSoftDeleteCleanupJob(
            _context,
            _fileStorageServiceMock.Object,
            Options.Create(_options),
            _loggerMock.Object);

        // Act
        var result = await job.ExecuteAsync(CancellationToken.None);

        // Assert
        result.Should().Be(0);

        var remainingKosts = await _context.KostProperties.IgnoreQueryFilters().ToListAsync();
        remainingKosts.Should().HaveCount(1);
    }

    [Test]
    public async Task ExecuteAsync_ExpiredKostWithRoomAndReviewImages_CollectsAllImagePaths()
    {
        // Arrange
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "reviewer@test.com",
            FullName = "Reviewer"
        };
        _context.Users.Add(user);

        List<string>? capturedPaths = null;
        _fileStorageServiceMock
            .Setup(s => s.DeleteStoredFilesAsync(
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()))
            .Callback<IEnumerable<string>, CancellationToken>(
                (paths, _) => capturedPaths = paths.ToList())
            .ReturnsAsync(ServiceResult<int>.Success(4));

        var kostId = Guid.NewGuid();
        var expiredKost = new KostProperty
        {
            Id = kostId,
            Name = "Expired Kost With Rooms And Reviews",
            Description = "Desc",
            Address = "Address",
            ContactName = "Owner",
            ContactNumber = "08123456789",
            Type = KostType.Mixed,
            DeletedAt = DateTime.UtcNow.AddDays(-31),
            Images =
            [
                new KostImage
                {
                    Id = Guid.NewGuid(),
                    KostId = kostId,
                    ImagePath = "/images/kosts/cover.webp",
                    ThumbnailPath = "   "
                }
            ],
            Rooms =
            [
                new Room
                {
                    Id = Guid.NewGuid(),
                    KostId = kostId,
                    Name = "Standard",
                    AvailableRooms = 1,
                    PriceMonthly = 1000000m,
                    Images =
                    [
                        new RoomImage
                        {
                            Id = Guid.NewGuid(),
                            ImagePath = "/images/rooms/room.webp",
                            ThumbnailPath = "/images/rooms/room_thumb.webp"
                        }
                    ]
                }
            ],
            Reviews =
            [
                new Review
                {
                    Id = Guid.NewGuid(),
                    KostId = kostId,
                    UserId = user.Id,
                    Rating = 5,
                    Images =
                    [
                        new ReviewImage
                        {
                            Id = Guid.NewGuid(),
                            ImagePath = "/images/reviews/review.webp",
                            ThumbnailPath = ""
                        }
                    ]
                }
            ]
        };
        _context.KostProperties.Add(expiredKost);
        await _context.SaveChangesAsync();

        var job = new KostSoftDeleteCleanupJob(
            _context,
            _fileStorageServiceMock.Object,
            Options.Create(_options),
            _loggerMock.Object);

        // Act
        var result = await job.ExecuteAsync(CancellationToken.None);

        // Assert
        result.Should().Be(1);
        capturedPaths.Should().NotBeNull();
        capturedPaths.Should().BeEquivalentTo<string>(
        [
            "/images/kosts/cover.webp",
            "/images/rooms/room.webp",
            "/images/rooms/room_thumb.webp",
            "/images/reviews/review.webp"
        ]);
    }
}
