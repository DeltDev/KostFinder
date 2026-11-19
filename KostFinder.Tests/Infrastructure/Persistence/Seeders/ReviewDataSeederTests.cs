using FluentAssertions;
using KostFinder.Infrastructure.Models;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Persistence.Seeders;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace KostFinder.Tests.Infrastructure.Persistence.Seeders;

[TestFixture]
public class ReviewDataSeederTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private ReviewDataSeeder _seeder = null!;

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
        _seeder = new ReviewDataSeeder(_context, NullLogger<ReviewDataSeeder>.Instance);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    private async Task AddSeedAuthorsAsync(params string[] emails)
    {
        foreach (var email in emails)
        {
            _context.Users.Add(new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = email,
                NormalizedUserName = email.ToUpperInvariant(),
                Email = email,
                NormalizedEmail = email.ToUpperInvariant(),
                FullName = email.Split('@')[0]
            });
        }

        await _context.SaveChangesAsync();
    }

    [Test]
    public async Task SeedAsync_EmptyDatabase_SeedsSampleReviewsWithImages()
    {
        // Arrange
        await AddSeedAuthorsAsync("user@kostfinder.com", "hr@kostfinder.com", "admin@kostfinder.com");

        // Act
        await _seeder.SeedAsync();

        // Assert
        var reviews = await _context.Reviews.Include(r => r.Images).ToListAsync();

        reviews.Should().HaveCount(12);
        reviews.Select(r => r.Rating).Should().BeEquivalentTo(new[] { 5, 4, 3, 5, 4, 2, 3, 2, 1, 4, 4, 5 });
        reviews.Should().OnlyContain(r => r.Rating >= 1 && r.Rating <= 5);
        reviews.SelectMany(r => r.Images).Should().HaveCount(7);
        reviews.SelectMany(r => r.Images).Should().OnlyContain(i =>
            i.ImagePath.StartsWith("/images/temp/reviews/") &&
            i.ThumbnailPath.EndsWith("_thumb.webp"));
        reviews.Should().OnlyContain(r => r.KostId != Guid.Empty && r.UserId != Guid.Empty);
        reviews.Should().OnlyContain(r => r.Comment.Length <= 1000);
        reviews.Should().OnlyContain(r => r.UpdatedAt == null);
    }

    [Test]
    public async Task SeedAsync_EmptyKostTable_CreatesParentKostProperties()
    {
        // Arrange
        await AddSeedAuthorsAsync("user@kostfinder.com", "hr@kostfinder.com", "admin@kostfinder.com");

        // Act
        await _seeder.SeedAsync();

        // Assert
        var kosts = await _context.KostProperties.ToListAsync();

        kosts.Should().HaveCount(2);
        kosts.Select(k => k.Name).Should().BeEquivalentTo("Kost Melati Salatiga", "Kost Anggrek Salatiga");
        kosts.Should().OnlyContain(k => k.ContactNumber.StartsWith("628"));
    }

    [Test]
    public async Task SeedAsync_AlreadySeeded_DoesNotDuplicateReviews()
    {
        // Arrange
        await AddSeedAuthorsAsync("user@kostfinder.com", "hr@kostfinder.com", "admin@kostfinder.com");
        await _seeder.SeedAsync();

        // Act
        await _seeder.SeedAsync();

        // Assert
        (await _context.Reviews.CountAsync()).Should().Be(12);
        (await _context.ReviewImages.CountAsync()).Should().Be(7);
        (await _context.KostProperties.CountAsync()).Should().Be(2);
    }

    [Test]
    public async Task SeedAsync_MissingAuthorAccounts_SeedsNoReviews()
    {
        // Act
        await _seeder.SeedAsync();

        // Assert
        (await _context.Reviews.IgnoreQueryFilters().CountAsync()).Should().Be(0);
        (await _context.ReviewImages.IgnoreQueryFilters().CountAsync()).Should().Be(0);
    }
}
