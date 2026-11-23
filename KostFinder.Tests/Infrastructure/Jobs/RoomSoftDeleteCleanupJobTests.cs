using FluentAssertions;
using KostFinder.Application.Common.Result;
using KostFinder.Application.Configurations;
using KostFinder.Application.Interfaces.Jobs;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Jobs;
using KostFinder.Tests.Support;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace KostFinder.Tests.Infrastructure.Jobs;

[TestFixture]
public class RoomSoftDeleteCleanupJobTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private Mock<IFileStorageService> _fileStorageServiceMock = null!;
    private Mock<ILogger<RoomSoftDeleteCleanupJob>> _loggerMock = null!;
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
            .ReturnsAsync(ServiceResult<int>.Success(1));

        _loggerMock = new Mock<ILogger<RoomSoftDeleteCleanupJob>>();
        _options = new SoftDeleteCleanupOptions
        {
            Room = new FeatureCleanupOptions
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
    public async Task ExecuteAsync_ExpiredRoomsExist_DeletesRoomsAndCallsFileStorageService()
    {
        // Arrange
        var parentKost = new KostProperty
        {
            Id = Guid.NewGuid(),
            Name = "Active Kost",
            Description = "Desc",
            Address = "Address",
            ContactName = "Owner",
            ContactNumber = "08123456789",
            Type = KostType.Mixed
        };
        _context.KostProperties.Add(parentKost);

        var expiredRoom = new Room
        {
            Id = Guid.NewGuid(),
            KostId = parentKost.Id,
            Name = "Room 101",
            DeletedAt = DateTime.UtcNow.AddDays(-35),
            Images = new List<RoomImage>
            {
                new() { Id = Guid.NewGuid(), ImagePath = "/images/rooms/r101.webp", ThumbnailPath = "/images/rooms/r101_thumb.webp" }
            }
        };
        _context.Rooms.Add(expiredRoom);
        await _context.SaveChangesAsync();

        var job = new RoomSoftDeleteCleanupJob(
            _context,
            _fileStorageServiceMock.Object,
            Options.Create(_options),
            _loggerMock.Object);

        // Act
        var result = await job.ExecuteAsync(CancellationToken.None);

        // Assert
        result.Should().Be(1);

        var remainingRooms = await _context.Rooms.IgnoreQueryFilters().ToListAsync();
        remainingRooms.Should().BeEmpty();

        _fileStorageServiceMock.Verify(s => s.DeleteStoredFilesAsync(
            It.Is<IEnumerable<string>>(paths => paths.Contains("/images/rooms/r101.webp")),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_RoomDeletionSaveFails_DoesNotDeletePhysicalFiles()
    {
        // Arrange
        var parentKost = new KostProperty
        {
            Id = Guid.NewGuid(),
            Name = "Active Kost",
            Description = "Desc",
            Address = "Address",
            ContactName = "Owner",
            ContactNumber = "08123456789",
            Type = KostType.Mixed
        };
        _context.KostProperties.Add(parentKost);

        var expiredRoom = new Room
        {
            Id = Guid.NewGuid(),
            KostId = parentKost.Id,
            Name = "Room 101",
            DeletedAt = DateTime.UtcNow.AddDays(-35),
            Images = new List<RoomImage>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    ImagePath = "/images/rooms/r101.webp",
                    ThumbnailPath = "/images/rooms/r101_thumb.webp"
                }
            }
        };
        _context.Rooms.Add(expiredRoom);
        await _context.SaveChangesAsync();

        using var failingContext = new AppDbContext(
            new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .AddInterceptors(new FailOnSaveInterceptor(typeof(Room)))
                .Options);

        var job = new RoomSoftDeleteCleanupJob(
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
    public async Task ExecuteAsync_RoomsWithinRetention_DoesNotDeleteRooms()
    {
        // Arrange
        var parentKost = new KostProperty
        {
            Id = Guid.NewGuid(),
            Name = "Active Kost",
            Description = "Desc",
            Address = "Address",
            ContactName = "Owner",
            ContactNumber = "08123456789",
            Type = KostType.Mixed
        };
        _context.KostProperties.Add(parentKost);

        var recentRoom = new Room
        {
            Id = Guid.NewGuid(),
            KostId = parentKost.Id,
            Name = "Room 102",
            DeletedAt = DateTime.UtcNow.AddDays(-5) // within 30 days
        };
        _context.Rooms.Add(recentRoom);
        await _context.SaveChangesAsync();

        var job = new RoomSoftDeleteCleanupJob(
            _context,
            _fileStorageServiceMock.Object,
            Options.Create(_options),
            _loggerMock.Object);

        // Act
        var result = await job.ExecuteAsync(CancellationToken.None);

        // Assert
        result.Should().Be(0);

        var remainingRooms = await _context.Rooms.IgnoreQueryFilters().ToListAsync();
        remainingRooms.Should().HaveCount(1);
    }
}
