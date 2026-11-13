using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KostFinder.Infrastructure.Persistence.Seeders;

public class ReviewDataSeeder
{
    private static readonly (string Name, string Address, KostType Type, decimal Latitude, decimal Longitude,
        string ContactName, string ContactNumber, decimal BasePriceMonthly)[] SampleKosts =
    [
        ("Kost Melati Salatiga", "Jl. Soekarno-Hatta No. 12, Salatiga", KostType.Mixed, -7.330500m, 110.498400m,
            "Bu Melati", "6281234567890", 850000m),
        ("Kost Anggrek Salatiga", "Jl. Diponegoro No. 45, Salatiga", KostType.Female, -7.324500m, 110.507200m,
            "Pak Anggrek", "6281298765432", 1200000m)
    ];

    private static readonly (string KostName, string AuthorEmail, int Rating, int? CleanlinessRating,
        int? SafetyRating, string Comment, (string Caption, string FileName)[] Images)[] SampleReviews =
    [
        ("Kost Melati Salatiga", "user@kostfinder.com", 5, 5, 4,
            "Kamar bersih, air panas lancar, dan pemiliknya ramah. Jarak ke kantor cuma lima menit naik motor.",
            [("Kamar tidur setelah dirapikan", "review-1.webp")]),
        ("Kost Melati Salatiga", "hr@kostfinder.com", 4, 4, 5,
            "Lokasi aman, parkir motor luas, dan lingkungan tenang. Cocok untuk karyawan baru Formulatrix.",
            [("Area parkir dan halaman depan", "review-2.webp")]),
        ("Kost Anggrek Salatiga", "user@kostfinder.com", 3, 3, null,
            "Harga sesuai fasilitas. Wi-Fi agak lambat saat jam sibuk, sisanya nyaman.", []),
        ("Kost Anggrek Salatiga", "admin@kostfinder.com", 4, null, 5,
            "Akses 24 jam berjalan baik dan keamanan lingkungan terjaga.", [("Gerbang akses 24 jam", "review-3.webp")])
    ];

    private readonly AppDbContext _context;
    private readonly ILogger<ReviewDataSeeder> _logger;

    public ReviewDataSeeder(AppDbContext context, ILogger<ReviewDataSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        if (await _context.Reviews.AnyAsync())
        {
            _logger.LogInformation("Review sample data is already seeded.");
            return;
        }

        var kosts = new Dictionary<string, KostProperty>(StringComparer.Ordinal);
        foreach (var sample in SampleKosts)
        {
            var kost = await _context.KostProperties.FirstOrDefaultAsync(k => k.Name == sample.Name);
            if (kost is null)
            {
                kost = new KostProperty
                {
                    Name = sample.Name,
                    Address = sample.Address,
                    Type = sample.Type,
                    Latitude = sample.Latitude,
                    Longitude = sample.Longitude,
                    ContactName = sample.ContactName,
                    ContactNumber = sample.ContactNumber,
                    BasePriceMonthly = sample.BasePriceMonthly,
                    Description = "Sample kost property seeded for review data.",
                    Status = PublicationStatus.Published
                };

                await _context.KostProperties.AddAsync(kost);
            }

            kosts[sample.Name] = kost;
        }

        var authors = await _context.Users
            .Where(u => u.Email != null)
            .ToListAsync();

        var reviews = new List<Review>();
        var skipped = 0;

        foreach (var sample in SampleReviews)
        {
            var author = authors.FirstOrDefault(u =>
                string.Equals(u.Email, sample.AuthorEmail, StringComparison.OrdinalIgnoreCase));

            if (author is null)
            {
                skipped++;
                continue;
            }

            var review = new Review
            {
                KostId = kosts[sample.KostName].Id,
                UserId = author.Id,
                Rating = sample.Rating,
                CleanlinessRating = sample.CleanlinessRating,
                SafetyRating = sample.SafetyRating,
                Comment = sample.Comment
            };

            foreach (var image in sample.Images)
            {
                review.Images.Add(new ReviewImage
                {
                    ImagePath = $"/images/temp/reviews/{image.FileName}",
                    ThumbnailPath = $"/images/temp/reviews/{Path.GetFileNameWithoutExtension(image.FileName)}_thumb.webp",
                    Caption = image.Caption
                });
            }

            reviews.Add(review);
        }

        if (reviews.Count == 0)
        {
            _logger.LogWarning("Review seed skipped: none of the seed authors exist.");
            return;
        }

        await _context.Reviews.AddRangeAsync(reviews);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Seeded {Count} sample reviews ({Images} review images).", reviews.Count,
            reviews.Sum(r => r.Images.Count));

        if (skipped > 0)
            _logger.LogWarning("Skipped {Count} sample reviews because the author account is missing.", skipped);
    }
}
