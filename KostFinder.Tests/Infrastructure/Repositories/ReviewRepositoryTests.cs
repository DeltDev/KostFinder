using FluentAssertions;
using KostFinder.Application.DTOs.Reviews;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Models;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Tests.Infrastructure.Repositories;

[TestFixture]
public class ReviewRepositoryTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private ReviewRepository _repository = null!;

    private static readonly Guid OwnerId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private static readonly Guid OtherOwnerId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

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

        SeedOwner(OwnerId, "Kost Owner A", "owner.a@kostfinder.com");
        SeedOwner(OtherOwnerId, "Kost Owner B", "owner.b@kostfinder.com");

        _repository = new ReviewRepository(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    [Test]
    public async Task GetPagedAsync_NoQueryProvided_ReturnsAllSixReviews()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        await SeedReviewsAsync(kost.Id, author.Id, 6);

        // Act
        var page = await _repository.GetPagedAsync(new ReviewQueryDto());

        // Assert
        page.Items.Should().HaveCount(6);
        page.TotalCount.Should().Be(6);
        page.PageSize.Should().Be(100);
        page.TotalPages.Should().Be(1);
        page.Items.Should().BeInDescendingOrder(review => review.CreatedAt);
    }

    [Test]
    public async Task GetPagedSelfAsync_ReturnsOnlyTheReviewsOfThatAuthor()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        var otherAuthor = await SeedUserAsync("Other User Demo", "other@kostfinder.com");
        await SeedReviewsAsync(kost.Id, author.Id, 3);
        await SeedReviewsAsync(kost.Id, otherAuthor.Id, 2);

        // Act
        var page = await _repository.GetPagedSelfAsync(author.Id, new ReviewQueryDto());

        // Assert
        page.Items.Should().HaveCount(3);
        page.TotalCount.Should().Be(3);
        page.TotalPages.Should().Be(1);
        page.Items.Should().OnlyContain(review => review.UserId == author.Id);
    }

    [Test]
    public async Task GetPagedAsync_SecondPage_ReturnsTheRemainingReviews()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        await SeedReviewsAsync(kost.Id, author.Id, 6);

        // Act
        var page = await _repository.GetPagedAsync(new ReviewQueryDto { PageNumber = 2, PageSize = 5 });

        // Assert
        page.Items.Should().HaveCount(1);
        page.PageNumber.Should().Be(2);
        page.HasPreviousPage.Should().BeTrue();
        page.HasNextPage.Should().BeFalse();
    }

    [Test]
    public async Task GetPagedAsync_SearchMatchesAuthorName_ReturnsOnlyThatAuthor()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        var otherAuthor = await SeedUserAsync("HR Manager", "hr@kostfinder.com");
        await SeedReviewsAsync(kost.Id, author.Id, 2);
        await SeedReviewsAsync(kost.Id, otherAuthor.Id, 1);

        // Act
        var page = await _repository.GetPagedAsync(new ReviewQueryDto { SearchTerm = "hr manager" });

        // Assert
        page.TotalCount.Should().Be(1);
        page.Items.Single().UserEmail.Should().Be("hr@kostfinder.com");
    }

    [Test]
    public async Task GetPagedAsync_SearchMatchesKostName_ReturnsThatKostsReviews()
    {
        // Arrange
        var melati = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var anggrek = await SeedKostAsync("Kost Anggrek Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        await SeedReviewsAsync(melati.Id, author.Id, 2);
        await SeedReviewsAsync(anggrek.Id, author.Id, 1);

        // Act
        var page = await _repository.GetPagedAsync(new ReviewQueryDto { SearchTerm = "anggrek" });

        // Assert
        page.TotalCount.Should().Be(1);
        page.Items.Single().KostName.Should().Be("Kost Anggrek Salatiga");
    }

    [Test]
    public async Task GetPagedAsync_MaxRatingTwo_ReturnsOnlyLowRatedReviews()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        await SeedReviewAsync(kost.Id, author.Id, 1, "Kotor dan bising.", DateTime.UtcNow.AddDays(-3));
        await SeedReviewAsync(kost.Id, author.Id, 2, "Air panas mati.", DateTime.UtcNow.AddDays(-2));
        await SeedReviewAsync(kost.Id, author.Id, 5, "Sangat nyaman.", DateTime.UtcNow.AddDays(-1));

        // Act
        var page = await _repository.GetPagedAsync(new ReviewQueryDto { MaxRating = 2 });

        // Assert
        page.TotalCount.Should().Be(2);
        page.Items.Select(review => review.Rating).Should().BeEquivalentTo([1, 2]);
    }

    [Test]
    public async Task CountLowRatedSinceAsync_MixedRatingsAndDates_ReturnsOnlyReviewsInsideWindow()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        var since = new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc);

        await SeedReviewAsync(kost.Id, author.Id, 1, "Terlalu lama.", since.AddDays(-1));
        await SeedReviewAsync(kost.Id, author.Id, 2, "Tepat di batas.", since);
        await SeedReviewAsync(kost.Id, author.Id, 3, "Rating cukup.", since.AddDays(1));
        await SeedReviewAsync(kost.Id, author.Id, 1, "Bising.", since.AddDays(1));
        await SeedReviewAsync(kost.Id, author.Id, 2, "Gelap.", since.AddDays(2));

        // Act
        var count = await _repository.CountLowRatedSinceAsync(2, since);

        // Assert
        count.Should().Be(3);
    }

    [Test]
    public async Task CountLowRatedSinceAsync_SoftDeletedKost_ExcludesItsReviews()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        var since = DateTime.UtcNow.AddDays(-30);
        await SeedReviewAsync(kost.Id, author.Id, 1, "Kotor.", since.AddDays(1));

        kost.DeletedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        // Act
        var count = await _repository.CountLowRatedSinceAsync(2, since);

        // Assert
        count.Should().Be(0);
    }

    [Test]
    public async Task GetRecentLowRatedAsync_MixedRatingsAndDates_ReturnsNewestMatchingReviewsInsideWindowWithinLimit()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        var since = new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc);

        await SeedReviewAsync(kost.Id, author.Id, 1, "Di luar jendela.", since.AddDays(-1));
        await SeedReviewAsync(kost.Id, author.Id, 2, "Tepat di batas.", since);
        await SeedReviewAsync(kost.Id, author.Id, 3, "Rating cukup.", since.AddDays(1));
        await SeedReviewAsync(kost.Id, author.Id, 1, "Bising.", since.AddDays(2));
        await SeedReviewAsync(
            kost.Id,
            author.Id,
            2,
            "Air keruh.",
            since.AddDays(2).AddHours(1)
        );

        // Act
        var reviews = await _repository.GetRecentLowRatedAsync(2, since, 3);

        // Assert
        reviews.Should().HaveCount(3);
        reviews
            .Select(review => review.Comment)
            .Should()
            .ContainInOrder("Air keruh.", "Bising.", "Tepat di batas.");
        reviews.Should().OnlyContain(review => review.Rating <= 2);
        reviews[0].UserName.Should().Be("Normal User Demo");
        reviews[0].KostName.Should().Be("Kost Melati Salatiga");
    }

    [Test]
    public async Task GetRecentLowRatedAsync_SoftDeletedKost_ExcludesItsReviews()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        await SeedReviewAsync(kost.Id, author.Id, 1, "Kotor.", DateTime.UtcNow.AddDays(-1));

        kost.DeletedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        // Act
        var reviews = await _repository.GetRecentLowRatedAsync(
            2,
            DateTime.UtcNow.AddDays(-30),
            3
        );

        // Assert
        reviews.Should().BeEmpty();
    }

    [Test]
    public async Task GetPagedAsync_OwnerFilter_ReturnsOnlyThatOwnersReviews()
    {
        // Arrange
        var owned = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var foreign = await SeedKostAsync("Kost Anggrek Salatiga", OtherOwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        await SeedReviewsAsync(owned.Id, author.Id, 2);
        await SeedReviewsAsync(foreign.Id, author.Id, 1);

        // Act
        var page = await _repository.GetPagedAsync(new ReviewQueryDto(), OwnerId);

        // Assert
        page.TotalCount.Should().Be(2);
        page.Items.Should().OnlyContain(review => review.KostOwnerId == OwnerId);
    }

    [Test]
    public async Task GetPagedAsync_ReviewHasImages_ReturnsImagesWithCaptions()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        var review = await SeedReviewAsync(kost.Id, author.Id, 5, "Kamar bersih.", DateTime.UtcNow);
        _context.ReviewImages.Add(new ReviewImage
        {
            ReviewId = review.Id,
            ImagePath = "/images/reviews/kamar.webp",
            ThumbnailPath = "/images/reviews/kamar_thumb.webp",
            Caption = "Kamar tidur setelah dirapikan"
        });
        await _context.SaveChangesAsync();

        // Act
        var page = await _repository.GetPagedAsync(new ReviewQueryDto());

        // Assert
        var image = page.Items.Single().Images.Should().ContainSingle().Subject;
        image.ImagePath.Should().Be("/images/reviews/kamar.webp");
        image.ThumbnailPath.Should().Be("/images/reviews/kamar_thumb.webp");
        image.Caption.Should().Be("Kamar tidur setelah dirapikan");
    }

    [Test]
    public async Task GetKostReviewsAsync_KostSelected_ReturnsOnlyThatKostsReviewsWithoutAccountDetails()
    {
        // Arrange
        var melati = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var anggrek = await SeedKostAsync("Kost Anggrek Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        await SeedReviewsAsync(melati.Id, author.Id, 2);
        await SeedReviewsAsync(anggrek.Id, author.Id, 1);

        // Act
        var page = await _repository.GetKostReviewsAsync(melati.Id, new KostReviewQueryDto());

        // Assert
        page.TotalCount.Should().Be(2);
        page.Items.Should().OnlyContain(review => review.UserName == "Normal User Demo");
        page.Items.Should().NotContain(review => review.Comment == string.Empty);
    }

    [Test]
    public async Task KostExistsAsync_ExistingKost_ReturnsTrue()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);

        // Act
        var exists = await _repository.KostExistsAsync(kost.Id);

        // Assert
        exists.Should().BeTrue();
    }

    [Test]
    public async Task KostExistsAsync_UnknownKost_ReturnsFalse()
    {
        // Act
        var exists = await _repository.KostExistsAsync(Guid.NewGuid());

        // Assert
        exists.Should().BeFalse();
    }

    [Test]
    public async Task GetKostAsync_ExistingKost_ReturnsIt()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);

        // Act
        var found = await _repository.GetKostAsync(kost.Id);

        // Assert
        found.Should().NotBeNull();
        found!.Id.Should().Be(kost.Id);
    }

    [Test]
    public async Task GetKostAsync_SoftDeletedKost_ReturnsNull()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        kost.DeletedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        // Act
        var found = await _repository.GetKostAsync(kost.Id);

        // Assert
        found.Should().BeNull();
    }


    [Test]
    public async Task GetForUpdateAsync_ReviewWithImages_IncludesItsImages()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        var review = await SeedReviewAsync(kost.Id, author.Id, 5, "Kamar bersih.", DateTime.UtcNow);
        _context.ReviewImages.Add(new ReviewImage
        {
            Id = Guid.NewGuid(),
            ReviewId = review.Id,
            ImagePath = "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
            ThumbnailPath = "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718_thumb.webp",
            Caption = "Satu"
        });
        _context.ReviewImages.Add(new ReviewImage
        {
            Id = Guid.NewGuid(),
            ReviewId = review.Id,
            ImagePath = "/images/temp/reviews/1a2b3c4d5e6f4a7b8c9d0e1f2a3b4c5d.webp",
            ThumbnailPath = "/images/temp/reviews/1a2b3c4d5e6f4a7b8c9d0e1f2a3b4c5d_thumb.webp",
            Caption = "Dua"
        });
        await _context.SaveChangesAsync();

        // Act
        var found = await _repository.GetForUpdateAsync(review.Id);

        // Assert
        found.Should().NotBeNull();
        found!.Images.Should().HaveCount(2);
    }

    [Test]
    public async Task UpdateAsync_RemovedImageAndEditedCaption_PersistsTheChanges()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        var review = await SeedReviewAsync(kost.Id, author.Id, 5, "Kamar bersih.", DateTime.UtcNow);
        var kept = new ReviewImage
        {
            Id = Guid.NewGuid(),
            ReviewId = review.Id,
            ImagePath = "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
            ThumbnailPath = "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718_thumb.webp",
            Caption = "Caption lama"
        };
        var removed = new ReviewImage
        {
            Id = Guid.NewGuid(),
            ReviewId = review.Id,
            ImagePath = "/images/temp/reviews/1a2b3c4d5e6f4a7b8c9d0e1f2a3b4c5d.webp",
            ThumbnailPath = "/images/temp/reviews/1a2b3c4d5e6f4a7b8c9d0e1f2a3b4c5d_thumb.webp",
            Caption = "Foto lama"
        };
        _context.ReviewImages.AddRange(kept, removed);
        await _context.SaveChangesAsync();

        var loaded = await _repository.GetForUpdateAsync(review.Id);
        loaded!.Comment = "Kamar bersih dan tenang.";
        loaded.Images.Remove(loaded.Images.Single(image => image.Id == removed.Id));
        loaded.Images.Single(image => image.Id == kept.Id).Caption = "Caption baru";

        // Act
        await _repository.UpdateAsync(loaded);

        // Assert
        _context.ChangeTracker.Clear();
        var stored = await _context.Reviews.Include(item => item.Images).SingleAsync(item => item.Id == review.Id);
        stored.Comment.Should().Be("Kamar bersih dan tenang.");
        stored.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        stored.Images.Should().ContainSingle()
            .Which.Caption.Should().Be("Caption baru");
    }

    [Test]
    public async Task UpdateAsync_NewImage_InsertsThePhoto()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        var review = await SeedReviewAsync(kost.Id, author.Id, 5, "Kamar bersih.", DateTime.UtcNow);

        var loaded = await _repository.GetForUpdateAsync(review.Id);
        loaded!.Images.Add(new ReviewImage
        {
            Id = Guid.NewGuid(),
            ReviewId = review.Id,
            ImagePath = "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
            ThumbnailPath = "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718_thumb.webp",
            Caption = "Foto baru"
        });

        // Act
        await _repository.UpdateAsync(loaded);

        // Assert
        _context.ChangeTracker.Clear();
        var stored = await _context.ReviewImages.SingleAsync(image => image.ReviewId == review.Id);
        stored.Caption.Should().Be("Foto baru");
    }

    [Test]
    public async Task DeleteAsync_ReviewWithImages_RemovesReviewAndItsImages()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        var review = await SeedReviewAsync(kost.Id, author.Id, 5, "Kamar bersih.", DateTime.UtcNow);
        _context.ReviewImages.Add(new ReviewImage
        {
            ReviewId = review.Id,
            ImagePath = "/images/reviews/kamar.webp",
            ThumbnailPath = "/images/reviews/kamar_thumb.webp",
            Caption = "Kamar tidur setelah dirapikan"
        });
        await _context.SaveChangesAsync();

        // Act
        await _repository.DeleteAsync(review);

        // Assert
        (await _context.Reviews.CountAsync()).Should().Be(0);
        (await _context.ReviewImages.CountAsync()).Should().Be(0);
    }

    [Test]
    public async Task DeleteAsync_ImagesNotTracked_CascadesReviewImageRows()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        var review = await SeedReviewAsync(kost.Id, author.Id, 5, "Kamar bersih.", DateTime.UtcNow);
        _context.ReviewImages.AddRange(
            new ReviewImage
            {
                ReviewId = review.Id,
                ImagePath = "/images/reviews/kamar.webp",
                ThumbnailPath = "/images/reviews/kamar_thumb.webp",
                Caption = "Kamar tidur setelah dirapikan"
            },
            new ReviewImage
            {
                ReviewId = review.Id,
                ImagePath = "/images/reviews/dapur.webp",
                ThumbnailPath = "/images/reviews/dapur_thumb.webp",
                Caption = "Dapur bersama"
            });
        await _context.SaveChangesAsync();

        // The images are stored but no longer tracked, so removing the review can only
        // take them with it through the database cascade.
        _context.ChangeTracker.Clear();

        // Act
        var untrackedReview = await _repository.GetByIdAsync(review.Id);
        await _repository.DeleteAsync(untrackedReview!);

        // Assert
        (await _context.Reviews.CountAsync()).Should().Be(0);
        (await _context.ReviewImages.IgnoreQueryFilters().CountAsync()).Should().Be(0);
    }

    [Test]
    public async Task DeleteAsync_ReviewWithImageFiles_LeavesImageFilesOnDisk()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        var review = await SeedReviewAsync(kost.Id, author.Id, 5, "Kamar bersih.", DateTime.UtcNow);

        var imageFolder = Path.Combine(Path.GetTempPath(), $"kostfinder-review-{Guid.NewGuid():N}");
        Directory.CreateDirectory(imageFolder);
        var imageFile = Path.Combine(imageFolder, "kamar.webp");
        var thumbnailFile = Path.Combine(imageFolder, "kamar_thumb.webp");
        await File.WriteAllBytesAsync(imageFile, [1, 2, 3]);
        await File.WriteAllBytesAsync(thumbnailFile, [4, 5, 6]);

        _context.ReviewImages.Add(new ReviewImage
        {
            ReviewId = review.Id,
            ImagePath = imageFile,
            ThumbnailPath = thumbnailFile,
            Caption = "Kamar tidur setelah dirapikan"
        });
        await _context.SaveChangesAsync();

        try
        {
            // Act
            await _repository.DeleteAsync(review);

            // Assert
            (await _context.ReviewImages.CountAsync()).Should().Be(0);
            File.Exists(imageFile).Should().BeTrue();
            File.Exists(thumbnailFile).Should().BeTrue();
        }
        finally
        {
            Directory.Delete(imageFolder, true);
        }
    }

    [Test]
    public async Task GetStillReferencedImagePathsAsync_PathsUsedByAStoredRow_ReturnsOnlyThoseStillStored()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        var review = await SeedReviewAsync(kost.Id, author.Id, 5, "Kamar bersih.", DateTime.UtcNow);
        _context.ReviewImages.Add(new ReviewImage
        {
            ReviewId = review.Id,
            ImagePath = "/images/reviews/kamar.webp",
            ThumbnailPath = "/images/reviews/kamar_thumb.webp",
            Caption = "Kamar tidur setelah dirapikan"
        });
        await _context.SaveChangesAsync();

        // Act
        var referenced = await _repository.GetStillReferencedImagePathsAsync(
        [
            "/images/reviews/kamar.webp",
            "/images/reviews/kamar_thumb.webp",
            "/images/reviews/dapur.webp"
        ]);

        // Assert
        referenced.Should().BeEquivalentTo(
            "/images/reviews/kamar.webp",
            "/images/reviews/kamar_thumb.webp");
    }

    private void SeedOwner(Guid id, string fullName, string email)
    {
        _context.Users.Add(new ApplicationUser
        {
            Id = id,
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            FullName = fullName
        });
        _context.SaveChanges();
    }

    [Test]
    public async Task TryAddAsync_ReviewWithCaptionedImage_PersistsReviewAndImageRows()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        var review = new Review
        {
            Id = Guid.NewGuid(),
            KostId = kost.Id,
            UserId = author.Id,
            Rating = 5,
            CleanlinessRating = 4,
            SafetyRating = 5,
            Comment = "Kamar bersih dan tenang.",
            CreatedAt = DateTime.UtcNow
        };
        review.Images.Add(new ReviewImage
        {
            Id = Guid.NewGuid(),
            ReviewId = review.Id,
            ImagePath = "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
            ThumbnailPath = "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718_thumb.webp",
            Caption = "Kamar tidur setelah dirapikan"
        });

        // Act
        var added = await _repository.TryAddAsync(review);

        // Assert
        added.Should().BeTrue();
        _context.ChangeTracker.Clear();
        var storedReview = await _context.Reviews
            .AsNoTracking()
            .FirstOrDefaultAsync(entity => entity.Id == review.Id);
        var storedImages = await _context.ReviewImages
            .AsNoTracking()
            .Where(image => image.ReviewId == review.Id)
            .ToListAsync();

        storedReview.Should().NotBeNull();
        storedReview!.Rating.Should().Be(5);
        storedReview.Comment.Should().Be("Kamar bersih dan tenang.");
        storedReview.UpdatedAt.Should().BeNull();
        storedImages.Should().ContainSingle().Which.Caption.Should().Be("Kamar tidur setelah dirapikan");
    }

    [Test]
    public async Task GetReviewDtoAsync_ExistingReview_ReturnsKostAuthorAndCaptionedImage()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        var review = await SeedReviewAsync(kost.Id, author.Id, 5, "Kamar bersih dan tenang.", DateTime.UtcNow);
        _context.ReviewImages.Add(new ReviewImage
        {
            Id = Guid.NewGuid(),
            ReviewId = review.Id,
            ImagePath = "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
            ThumbnailPath = "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718_thumb.webp",
            Caption = "Kamar tidur setelah dirapikan"
        });
        await _context.SaveChangesAsync();

        // Act
        var dto = await _repository.GetReviewDtoAsync(review.Id);

        // Assert
        dto.Should().NotBeNull();
        dto!.KostName.Should().Be("Kost Melati Salatiga");
        dto.UserName.Should().Be("Normal User Demo");
        dto.UserEmail.Should().Be("user@kostfinder.com");
        dto.Rating.Should().Be(5);
        dto.UpdatedAt.Should().BeNull();
        dto.Images.Should().ContainSingle().Which.Caption.Should().Be("Kamar tidur setelah dirapikan");
    }

    [Test]
    public async Task GetReviewDtoAsync_UpdatedReview_ReturnsUpdatedAtTimestamp()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        var updatedAt = DateTime.UtcNow;
        var review = await SeedReviewAsync(kost.Id, author.Id, 5, "Kamar bersih dan tenang.", DateTime.UtcNow);
        review.UpdatedAt = updatedAt;
        await _context.SaveChangesAsync();

        // Act
        var dto = await _repository.GetReviewDtoAsync(review.Id);

        // Assert
        dto.Should().NotBeNull();
        dto!.UpdatedAt.Should().Be(updatedAt);
    }

    [Test]
    public async Task TryAddAsync_DuplicateIdempotencyKey_ReturnsFalse()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        var first = CreateReview(kost.Id, author.Id, "retry-key");
        var second = CreateReview(kost.Id, author.Id, "retry-key");

        // Act
        var firstAdded = await _repository.TryAddAsync(first);
        var secondAdded = await _repository.TryAddAsync(second);

        // Assert
        firstAdded.Should().BeTrue();
        secondAdded.Should().BeFalse();
    }

    [Test]
    public async Task TryAddAsync_RepeatedReviewWithoutKey_InsertsBoth()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");

        // Act
        var firstAdded = await _repository.TryAddAsync(CreateReview(kost.Id, author.Id, null));
        var secondAdded = await _repository.TryAddAsync(CreateReview(kost.Id, author.Id, null));

        // Assert
        firstAdded.Should().BeTrue();
        secondAdded.Should().BeTrue();
    }

    [Test]
    public async Task GetByIdempotencyKeyAsync_ExistingKey_ReturnsStoredReview()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        await _repository.TryAddAsync(CreateReview(kost.Id, author.Id, "retry-key"));

        // Act
        var found = await _repository.GetByIdempotencyKeyAsync(author.Id, "retry-key");

        // Assert
        found.Should().NotBeNull();
        found!.KostName.Should().Be("Kost Melati Salatiga");
        found.UserEmail.Should().Be("user@kostfinder.com");
    }

    [Test]
    public async Task GetOwnerReviewStatsAsync_ReviewsAcrossOwnedKosts_ReturnsAggregateRatingAndCount()
    {
        // Arrange
        var melati = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var anggrek = await SeedKostAsync("Kost Anggrek Salatiga", OwnerId);
        var foreign = await SeedKostAsync("Kost Cempaka", OtherOwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        await SeedReviewAsync(melati.Id, author.Id, 5, "Bersih.", DateTime.UtcNow.AddDays(-1));
        await SeedReviewAsync(melati.Id, author.Id, 4, "Nyaman.", DateTime.UtcNow.AddDays(-2));
        await SeedReviewAsync(anggrek.Id, author.Id, 3, "Cukup.", DateTime.UtcNow.AddDays(-3));
        await SeedReviewAsync(foreign.Id, author.Id, 1, "Kotor.", DateTime.UtcNow.AddDays(-1));

        // Act
        var stats = await _repository.GetOwnerReviewStatsAsync(OwnerId);

        // Assert
        stats.ReviewCount.Should().Be(3);
        stats.AverageRating.Should().Be(4m);
    }

    [Test]
    public async Task GetOwnerReviewStatsAsync_OwnerHasNoReviews_ReturnsZeroedStats()
    {
        // Arrange
        await SeedKostAsync("Kost Melati Salatiga", OwnerId);

        // Act
        var stats = await _repository.GetOwnerReviewStatsAsync(OwnerId);

        // Assert
        stats.ReviewCount.Should().Be(0);
        stats.AverageRating.Should().Be(0m);
    }

    [Test]
    public async Task GetRecentByOwnerAsync_MixedOwners_ReturnsNewestOwnerReviewsWithNames()
    {
        // Arrange
        var owned = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var foreign = await SeedKostAsync("Kost Anggrek Salatiga", OtherOwnerId);
        var author = await SeedUserAsync("Sari Wulandari", "sari@kostfinder.com");
        var newest = await SeedReviewAsync(
            owned.Id,
            author.Id,
            5,
            "Kamar bersih.",
            DateTime.UtcNow.AddDays(-1)
        );
        var older = await SeedReviewAsync(
            owned.Id,
            author.Id,
            2,
            "Air panas mati.",
            DateTime.UtcNow.AddDays(-2)
        );
        await SeedReviewAsync(
            foreign.Id,
            author.Id,
            1,
            "Tidak sesuai foto.",
            DateTime.UtcNow
        );

        // Act
        var reviews = await _repository.GetRecentByOwnerAsync(OwnerId, 4);

        // Assert
        reviews.Should().HaveCount(2);
        reviews.Select(review => review.Id).Should().ContainInOrder(newest.Id, older.Id);
        reviews.Should().OnlyContain(review => review.KostName == "Kost Melati Salatiga");
        reviews.Should().OnlyContain(review => review.ReviewerName == "Sari Wulandari");
        reviews[0].Rating.Should().Be(5);
        reviews[0].Comment.Should().Be("Kamar bersih.");
    }

    [Test]
    public async Task GetRecentByOwnerAsync_LimitRequested_ReturnsAtMostThatManyItems()
    {
        // Arrange
        var kost = await SeedKostAsync("Kost Melati Salatiga", OwnerId);
        var author = await SeedUserAsync("Normal User Demo", "user@kostfinder.com");
        await SeedReviewsAsync(kost.Id, author.Id, 5);

        // Act
        var reviews = await _repository.GetRecentByOwnerAsync(OwnerId, 2);

        // Assert
        reviews.Should().HaveCount(2);
    }

    private static Review CreateReview(Guid kostId, Guid userId, string? idempotencyKey)
    {
        return new Review
        {
            Id = Guid.NewGuid(),
            KostId = kostId,
            UserId = userId,
            Rating = 5,
            Comment = "Kamar bersih dan tenang.",
            CreatedAt = DateTime.UtcNow,
            IdempotencyKey = idempotencyKey
        };
    }

    private async Task<KostProperty> SeedKostAsync(string name, Guid ownerId)
    {
        var kost = new KostProperty
        {
            Id = Guid.NewGuid(),
            Name = name,
            Address = "Jl. Soekarno-Hatta No. 12, Salatiga",
            Type = KostType.Mixed,
            Latitude = -7.330500m,
            Longitude = 110.498400m,
            ContactName = "Bu Melati",
            ContactNumber = "6281234567890",
            BasePriceMonthly = 850000m,
            Description = "Sample kost for review tests.",
            OwnerId = ownerId,
            Status = PublicationStatus.Public
        };

        _context.KostProperties.Add(kost);
        await _context.SaveChangesAsync();

        return kost;
    }

    private async Task<ApplicationUser> SeedUserAsync(string fullName, string email)
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            FullName = fullName
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return user;
    }

    private async Task SeedReviewsAsync(Guid kostId, Guid userId, int count)
    {
        for (var index = 0; index < count; index++)
        {
            await SeedReviewAsync(
                kostId,
                userId,
                5,
                $"Ulasan nomor {index + 1}.",
                DateTime.UtcNow.AddMinutes(-index));
        }
    }

    private async Task<Review> SeedReviewAsync(
        Guid kostId,
        Guid userId,
        int rating,
        string comment,
        DateTime createdAt)
    {
        var review = new Review
        {
            Id = Guid.NewGuid(),
            KostId = kostId,
            UserId = userId,
            Rating = rating,
            CleanlinessRating = rating,
            SafetyRating = rating,
            Comment = comment,
            CreatedAt = createdAt
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        return review;
    }
}
