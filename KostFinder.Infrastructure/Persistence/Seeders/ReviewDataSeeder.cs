using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KostFinder.Infrastructure.Persistence.Seeders;

public class ReviewDataSeeder
{
    private const string ReviewImageFolder = "/images/temp/reviews/";

    private static readonly (string Name, string Address, KostType Type, decimal Latitude, decimal Longitude,
        string ContactName, string ContactNumber, decimal BasePriceMonthly)[] SampleKosts =
    [
        ("Kost Melati Salatiga", "Jl. Soekarno-Hatta No. 12, Salatiga", KostType.Mixed, -7.330500m, 110.498400m,
            "Bu Melati", "6281234567890", 850000m),
        ("Kost Anggrek Salatiga", "Jl. Diponegoro No. 45, Salatiga", KostType.Female, -7.324500m, 110.507200m,
            "Pak Anggrek", "6281298765432", 1200000m)
    ];

    /// <summary>
    ///     Dummy reviews used by the moderation screen. <c>DaysAgo</c> keeps the list ordered newest first once it
    ///     is spread over several pages, and the ratings deliberately include low ones so the rating filters have
    ///     something to show. Samples whose kost or author is missing are skipped, so the same list works on a fresh
    ///     database and on one that already holds the kost catalog.
    /// </summary>
    private static readonly (string KostName, string AuthorEmail, int Rating, int? CleanlinessRating,
        int? SafetyRating, string Comment, int DaysAgo, (string Caption, string FileName)[] Images)[] SampleReviews =
    [
        ("Kost Melati Salatiga", "user@kostfinder.com", 5, 5, 4,
            "Kamar bersih, air panas lancar, dan pemiliknya ramah. Jarak ke kantor cuma lima menit naik motor.",
            2, [("Kamar tidur setelah dirapikan", "79fd14bd8b384e67beaeca3693a964e3.webp")]),
        ("Kost Melati Salatiga", "hr@kostfinder.com", 4, 4, 5,
            "Lokasi aman, parkir motor luas, dan lingkungan tenang. Cocok untuk karyawan baru Formulatrix.",
            3, [("Area parkir dan halaman depan", "27b95c51119a4c16a42b3e99847b28f3.webp")]),
        ("Kost Anggrek Salatiga", "user@kostfinder.com", 3, 3, null,
            "Harga sesuai fasilitas. Wi-Fi agak lambat saat jam sibuk, sisanya nyaman.",
            4, []),
        ("Kost Melati Salatiga", "admin@kostfinder.com", 5, 4, 5,
            "Pengelola responsif, keluhan lampu kamar mandi selesai di hari yang sama.",
            5, [("Kamar mandi dalam", "c79aecf7b5694f57aa15388ee5b81fd5.webp")]),
        ("Kost Anggrek Salatiga", "admin@kostfinder.com", 4, null, 5,
            "Akses 24 jam berjalan baik dan keamanan lingkungan terjaga.",
            7, [("Gerbang akses 24 jam", "387c53ee292449afba48bacef659ae80.webp")]),
        ("Kost Melati Salatiga", "user@kostfinder.com", 2, 2, 3,
            "Wi-Fi sering putus saat malam. Untuk kerja remote perlu siapkan hotspot sendiri.",
            8, []),
        ("Kost Melati Salatiga", "hr@kostfinder.com", 3, 3, 3,
            "Air panas kadang mati pagi hari, tapi kamar cukup luas untuk dua orang.",
            9, [("Ruang utama dan meja kerja", "db58270ae79c4ae89f39dd614f91acf7.webp")]),
        ("Kost Anggrek Salatiga", "hr@kostfinder.com", 2, 2, 2,
            "Suasana malam cukup bising karena dekat jalan utama, sebaiknya bawa penutup telinga.",
            10, []),
        ("Kost Melati Salatiga", "admin@kostfinder.com", 1, 2, 1,
            "Kebersihan kurang pada kunjungan terakhir, sampah menumpuk di dapur bersama.",
            11, []),
        ("Kost Melati Salatiga", "user@kostfinder.com", 4, 5, 4,
            "Parkir luas dan dapur bersama bersih. Harga masih masuk akal untuk area Salatiga.",
            12, [("Dapur bersama", "987d083aa1be440588208eecf878bef1.webp")]),
        ("Kost Anggrek Salatiga", "user@kostfinder.com", 4, 4, 4,
            "Dapur dan ruang tamu terawat, cocok untuk penghuni yang suka masak sendiri.",
            13, [("Ruang tamu bersama", "485ea98e3fb94ea8ad3a7855ac845314.webp")]),
        ("Kost Melati Salatiga", "hr@kostfinder.com", 5, 5, 5,
            "Rekomendasi untuk karyawan baru: dekat kantor, aman, dan pemiliknya cepat merespons WhatsApp.",
            15, []),
        ("Kost Griya Formulatrix Asri", "user@kostfinder.com", 5, 5, 4,
            "Kamar mandi dalam dan AC berfungsi baik. Jarak ke kantor kurang dari sepuluh menit jalan kaki.",
            6, [("Kamar dengan AC dan kasur", "deb057f937fd43dbb3f45db6dcc91499.webp")]),
        ("Kost Putri Melati Cantika", "hr@kostfinder.com", 4, 4, 4,
            "Lingkungan putri yang tenang dan bersih, ada Wi-Fi cepat untuk kerja.",
            14, [])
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
        await EnsureSampleKostsAsync();

        var sampleKostNames = SampleReviews
            .Select(sample => sample.KostName)
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        var kosts = (await _context.KostProperties
                .Where(kost => sampleKostNames.Contains(kost.Name))
                .ToListAsync())
            .ToDictionary(kost => kost.Name, StringComparer.Ordinal);

        var authors = await _context.Users
            .Where(user => user.Email != null)
            .ToListAsync();

        var existingReviews = await _context.Reviews
            .Select(review => new { review.KostId, review.UserId, review.Comment })
            .ToListAsync();

        var reviews = new List<Review>();
        var skipped = 0;

        foreach (var sample in SampleReviews)
        {
            if (!kosts.TryGetValue(sample.KostName, out var kost))
            {
                skipped++;
                continue;
            }

            var author = authors.FirstOrDefault(user =>
                string.Equals(user.Email, sample.AuthorEmail, StringComparison.OrdinalIgnoreCase));

            if (author is null)
            {
                skipped++;
                continue;
            }

            var alreadySeeded = existingReviews.Any(review =>
                review.KostId == kost.Id
                && review.UserId == author.Id
                && review.Comment == sample.Comment);

            if (alreadySeeded)
            {
                continue;
            }

            var review = new Review
            {
                KostId = kost.Id,
                UserId = author.Id,
                Rating = sample.Rating,
                CleanlinessRating = sample.CleanlinessRating,
                SafetyRating = sample.SafetyRating,
                Comment = sample.Comment,
                CreatedAt = DateTime.UtcNow.AddDays(-sample.DaysAgo),
                UpdatedAt = null
            };

            foreach (var image in sample.Images)
            {
                review.Images.Add(new ReviewImage
                {
                    ImagePath = $"{ReviewImageFolder}{image.FileName}",
                    ThumbnailPath = $"{ReviewImageFolder}{Path.GetFileNameWithoutExtension(image.FileName)}_thumb.webp",
                    Caption = image.Caption
                });
            }

            reviews.Add(review);
        }

        if (reviews.Count == 0)
        {
            _logger.LogInformation("Review sample data is already seeded.");
            return;
        }

        await _context.Reviews.AddRangeAsync(reviews);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Seeded {Count} sample reviews ({Images} review images).", reviews.Count,
            reviews.Sum(review => review.Images.Count));

        if (skipped > 0)
            _logger.LogWarning("Skipped {Count} sample reviews because the kost or author account is missing.",
                skipped);
    }

    private async Task EnsureSampleKostsAsync()
    {
        foreach (var sample in SampleKosts)
        {
            var exists = await _context.KostProperties
                .AnyAsync(kost => kost.Name == sample.Name);

            if (exists)
            {
                continue;
            }

            await _context.KostProperties.AddAsync(new KostProperty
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
                Status = PublicationStatus.Public
            });
        }

        await _context.SaveChangesAsync();
    }
}
