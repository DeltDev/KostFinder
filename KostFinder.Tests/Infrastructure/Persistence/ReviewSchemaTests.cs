using FluentAssertions;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Models;
using KostFinder.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Tests.Infrastructure.Persistence;

[TestFixture]
public class ReviewSchemaTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;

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
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    private List<(string Name, string Type, bool NotNull, bool IsPrimaryKey)> ReadTableColumns(string table)
    {
        using var command = _connection.CreateCommand();
        command.CommandText = $"PRAGMA table_info('{table}')";

        var columns = new List<(string Name, string Type, bool NotNull, bool IsPrimaryKey)>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            columns.Add((
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt64(3) == 1,
                reader.GetInt64(5) == 1));
        }

        return columns;
    }

    private async Task<(KostProperty Kost, ApplicationUser Author)> AddParentRowsAsync()
    {
        var author = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "reviewer@kostfinder.com",
            NormalizedUserName = "REVIEWER@KOSTFINDER.COM",
            Email = "reviewer@kostfinder.com",
            NormalizedEmail = "REVIEWER@KOSTFINDER.COM",
            FullName = "Review Author"
        };

        var kost = new KostProperty
        {
            Name = "Kost Melati",
            Address = "Jl. Soekarno-Hatta No. 12",
            Type = KostType.Mixed,
            ContactName = "Bu Melati",
            ContactNumber = "6281234567890",
            Status = PublicationStatus.Public
        };

        _context.Users.Add(author);
        _context.KostProperties.Add(kost);
        await _context.SaveChangesAsync();

        return (kost, author);
    }

    private static Review BuildReview(Guid kostId, Guid userId) => new()
    {
        KostId = kostId,
        UserId = userId,
        Rating = 5,
        CleanlinessRating = 4,
        SafetyRating = 5,
        Comment = "Kamar bersih dan pemiliknya ramah."
    };

    [Test]
    public void OnModelCreating_SqliteDatabase_CreatesReviewsTableMatchingErd()
    {
        // Act
        var columns = ReadTableColumns("Reviews");

        // Assert
        columns.Select(c => c.Name).Should().Equal(
            "Id",
            "KostId",
            "UserId",
            "Rating",
            "CleanlinessRating",
            "SafetyRating",
            "Comment",
            "CreatedAt",
            "UpdatedAt",
            "IdempotencyKey");

        columns.Single(c => c.Name == "Id").IsPrimaryKey.Should().BeTrue();
        columns.Single(c => c.Name == "KostId").NotNull.Should().BeTrue();
        columns.Single(c => c.Name == "UserId").NotNull.Should().BeTrue();
        columns.Single(c => c.Name == "Rating").Type.Should().Be("INTEGER");
        columns.Single(c => c.Name == "Rating").NotNull.Should().BeTrue();
        columns.Single(c => c.Name == "CleanlinessRating").NotNull.Should().BeFalse();
        columns.Single(c => c.Name == "SafetyRating").NotNull.Should().BeFalse();
        columns.Single(c => c.Name == "Comment").NotNull.Should().BeTrue();
        columns.Single(c => c.Name == "CreatedAt").NotNull.Should().BeTrue();
        columns.Single(c => c.Name == "UpdatedAt").Type.Should().Be("TEXT");
        columns.Single(c => c.Name == "UpdatedAt").NotNull.Should().BeFalse();
        columns.Single(c => c.Name == "IdempotencyKey").Type.Should().Be("TEXT");
        columns.Single(c => c.Name == "IdempotencyKey").NotNull.Should().BeFalse();
    }

    [Test]
    public void OnModelCreating_SqliteDatabase_CreatesReviewImagesTableMatchingErd()
    {
        // Act
        var columns = ReadTableColumns("ReviewImages");

        // Assert
        columns.Select(c => c.Name).Should().Equal(
            "Id",
            "ReviewId",
            "ImagePath",
            "ThumbnailPath",
            "Caption");

        columns.Single(c => c.Name == "Id").IsPrimaryKey.Should().BeTrue();
        columns.Single(c => c.Name == "ReviewId").NotNull.Should().BeTrue();
        columns.Single(c => c.Name == "ImagePath").NotNull.Should().BeTrue();
        columns.Single(c => c.Name == "ThumbnailPath").NotNull.Should().BeTrue();
        columns.Single(c => c.Name == "Caption").NotNull.Should().BeTrue();
    }

    [Test]
    public async Task SaveChanges_ReviewWithImages_PersistsEveryErdField()
    {
        // Arrange
        var (kost, author) = await AddParentRowsAsync();
        var review = BuildReview(kost.Id, author.Id);
        review.Images.Add(new ReviewImage
        {
            ImagePath = "/images/temp/reviews/review-1.webp",
            ThumbnailPath = "/images/temp/reviews/review-1_thumb.webp",
            Caption = "Kamar tidur"
        });

        // Act
        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        // Assert
        var persisted = await _context.Reviews.Include(r => r.Images).SingleAsync();
        persisted.KostId.Should().Be(kost.Id);
        persisted.UserId.Should().Be(author.Id);
        persisted.Rating.Should().Be(5);
        persisted.CleanlinessRating.Should().Be(4);
        persisted.SafetyRating.Should().Be(5);
        persisted.Comment.Should().Be("Kamar bersih dan pemiliknya ramah.");
        persisted.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        persisted.UpdatedAt.Should().BeNull();

        var image = persisted.Images.Single();
        image.ReviewId.Should().Be(review.Id);
        image.ImagePath.Should().Be("/images/temp/reviews/review-1.webp");
        image.ThumbnailPath.Should().Be("/images/temp/reviews/review-1_thumb.webp");
        image.Caption.Should().Be("Kamar tidur");
    }

    [Test]
    public async Task SaveChanges_ReviewWithUpdatedAt_PersistsTimestamp()
    {
        // Arrange
        var (kost, author) = await AddParentRowsAsync();
        var review = BuildReview(kost.Id, author.Id);
        var timestamp = new DateTime(2026, 11, 19, 14, 0, 0, DateTimeKind.Utc);
        review.UpdatedAt = timestamp;

        // Act
        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        // Assert
        var persisted = await _context.Reviews.SingleAsync();
        persisted.UpdatedAt.Should().Be(timestamp);
    }

    [Test]
    public async Task SaveChanges_ReviewWithoutOptionalRatings_PersistsNullSubScores()
    {
        // Arrange
        var (kost, author) = await AddParentRowsAsync();
        var review = BuildReview(kost.Id, author.Id);
        review.CleanlinessRating = null;
        review.SafetyRating = null;

        // Act
        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        // Assert
        var persisted = await _context.Reviews.SingleAsync();
        persisted.CleanlinessRating.Should().BeNull();
        persisted.SafetyRating.Should().BeNull();
        persisted.Comment.Should().NotBeNull();
    }

    [TestCase(0)]
    [TestCase(6)]
    public async Task SaveChanges_RatingOutsideOneToFive_IsRejectedByDatabase(int rating)
    {
        // Arrange
        var (kost, author) = await AddParentRowsAsync();
        var review = BuildReview(kost.Id, author.Id);
        review.Rating = rating;

        // Act
        var act = async () =>
        {
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
        };

        // Assert
        await act.Should().ThrowAsync<DbUpdateException>();
    }

    [Test]
    public async Task Remove_ReviewWithImages_CascadesToReviewImages()
    {
        // Arrange
        var (kost, author) = await AddParentRowsAsync();
        var review = BuildReview(kost.Id, author.Id);
        review.Images.Add(new ReviewImage
        {
            ImagePath = "/images/temp/reviews/review-1.webp",
            ThumbnailPath = "/images/temp/reviews/review-1_thumb.webp"
        });
        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        // Act
        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();

        // Assert
        (await _context.Reviews.CountAsync()).Should().Be(0);
        (await _context.ReviewImages.IgnoreQueryFilters().CountAsync()).Should().Be(0);
    }

    [Test]
    public async Task Remove_KostWithReviews_CascadesToReviewsAndReviewImages()
    {
        // Arrange
        var (kost, author) = await AddParentRowsAsync();
        var review = BuildReview(kost.Id, author.Id);
        review.Images.Add(new ReviewImage
        {
            ImagePath = "/images/temp/reviews/review-1.webp",
            ThumbnailPath = "/images/temp/reviews/review-1_thumb.webp"
        });
        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        // Act
        _context.KostProperties.Remove(kost);
        await _context.SaveChangesAsync();

        // Assert
        (await _context.Reviews.IgnoreQueryFilters().CountAsync()).Should().Be(0);
        (await _context.ReviewImages.IgnoreQueryFilters().CountAsync()).Should().Be(0);
    }
}
