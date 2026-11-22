using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KostFinder.Infrastructure.Persistence.Seeders;

public class FacilityDataSeeder
{
    private static readonly (string Name, FacilityCategory Category, string IconName)[] DefaultFacilities =
    [
        // Room
        ("Kamar Mandi Dalam", FacilityCategory.Room, "bath"),
        ("AC", FacilityCategory.Room, "air-vent"),
        ("Wi-Fi", FacilityCategory.Shared, "wifi"),
        ("Kasur", FacilityCategory.Room, "bed-double"),
        ("Lemari", FacilityCategory.Room, "archive"),
        ("Meja Kerja", FacilityCategory.Room, "laptop"),
        ("Pemanas Air", FacilityCategory.Room, "shower-head"),

        // Shared
        ("Dapur Bersama", FacilityCategory.Shared, "cooking-pot"),
        ("Parkir Mobil", FacilityCategory.Shared, "car"),
        ("Parkir Motor", FacilityCategory.Shared, "bike"),
        ("Kulkas", FacilityCategory.Shared, "refrigerator"),
        ("Mesin Cuci", FacilityCategory.Shared, "washing-machine"),
        ("Ruang Tamu", FacilityCategory.Shared, "sofa"),

        // Environment
        ("CCTV", FacilityCategory.Environment, "cctv"),
        ("Keamanan 24 Jam", FacilityCategory.Environment, "shield-check"),
        ("Akses 24 Jam", FacilityCategory.Environment, "clock"),

        // Policy
        ("Jam Malam", FacilityCategory.Policy, "moon"),
        ("Pet Friendly", FacilityCategory.Policy, "paw-print"),
        ("Boleh Merokok", FacilityCategory.Policy, "cigarette"),
        ("Guest Allowed", FacilityCategory.Policy, "users")
    ];

    private readonly AppDbContext _context;
    private readonly ILogger<FacilityDataSeeder> _logger;

    public FacilityDataSeeder(AppDbContext context, ILogger<FacilityDataSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        var existingNames = await _context.Facilities
            .Select(f => f.Name)
            .ToListAsync();

        var existingNameSet = existingNames.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var facilitiesToAdd = DefaultFacilities
            .Where(f => !existingNameSet.Contains(f.Name))
            .Select(f => new Facility
            {
                Name = f.Name,
                Category = f.Category,
                IconName = f.IconName
            })
            .ToList();

        if (facilitiesToAdd.Count == 0)
        {
            _logger.LogInformation("Facility master data is already seeded.");
            return;
        }

        await _context.Facilities.AddRangeAsync(facilitiesToAdd);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Seeded {Count} default facilities.", facilitiesToAdd.Count);
    }
}
