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
public class ImageReferenceRepositoryTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;

        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    [Test]
    public async Task GetAllReferencedImagePathsAsync_KostRoomAndReviewPhotos_ReturnsEveryImageAndThumbnailPath()
    {
        // Arrange
        var author = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "user@kostfinder.com",
            NormalizedUserName = "USER@KOSTFINDER.COM",
            Email = "user@kostfinder.com",
            NormalizedEmail = "USER@KOSTFINDER.COM",
            FullName = "Normal User Demo"
        };

        var kost = new KostProperty
        {
            Id = Guid.NewGuid(),
            Name = "Kost Melati Salatiga",
            Address = "Jl. Soekarno-Hatta No. 12, Salatiga",
            Type = KostType.Mixed,
            ContactName = "Bu Melati",
            ContactNumber = "6281234567890",
            Status = PublicationStatus.Public
        };

        var room = new Room { Id = Guid.NewGuid(), KostId = kost.Id, Name = "Kamar A" };

        var review = new Review
        {
            Id = Guid.NewGuid(),
            KostId = kost.Id,
            UserId = author.Id,
            Rating = 5,
            Comment = "Kamar bersih dan tenang."
        };

        kost.Images.Add(new KostImage
        {
            Id = Guid.NewGuid(),
            KostId = kost.Id,
            ImagePath = "/images/kosts/a.webp",
            ThumbnailPath = "/images/kosts/a_thumb.webp"
        });

        room.Images.Add(new RoomImage
        {
            Id = Guid.NewGuid(),
            RoomId = room.Id,
            ImagePath = "/images/rooms/b.webp",
            ThumbnailPath = "/images/rooms/b_thumb.webp"
        });

        review.Images.Add(new ReviewImage
        {
            Id = Guid.NewGuid(),
            ReviewId = review.Id,
            ImagePath = "/images/temp/reviews/c.webp",
            ThumbnailPath = "/images/temp/reviews/c_thumb.webp"
        });

        _context.Users.Add(author);
        _context.KostProperties.Add(kost);
        _context.Rooms.Add(room);
        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        var repository = new ImageReferenceRepository(_context);

        // Act
        var referenced = await repository.GetAllReferencedImagePathsAsync();

        // Assert
        referenced.Should().BeEquivalentTo(
            [
                "/images/kosts/a.webp",
                "/images/kosts/a_thumb.webp",
                "/images/rooms/b.webp",
                "/images/rooms/b_thumb.webp",
                "/images/temp/reviews/c.webp",
                "/images/temp/reviews/c_thumb.webp"
            ]
        );
    }
}
