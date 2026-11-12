using KostFinder.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KostFinder.Infrastructure.Persistence.Seeders;

public class OfficeDataSeeder
{
    private static readonly (string Name, string Address, string City, decimal Latitude, decimal Longitude)[] DefaultOffices =
    [
        (
            "Formulatrix New Building (PT. Promanufacture Indonesia) Salatiga",
            "Jl. Soekarno Hatta No.14, Cebongan, Kec. Argomulyo, Kota Salatiga, Jawa Tengah 50736",
            "Salatiga",
            -7.354570946569807m,
            110.51236536921692m
        ),
        (
            "PT. Formulatrix Indonesia Salatiga",
            "Jl. Soekarno Hatta No.121, Cebongan, Kec. Argomulyo, Kota Salatiga, Jawa Tengah 50731",
            "Salatiga",
            -7.366326645028756m,
            110.51434726468285m
        ),
        (
            "PT. Promanufacture Indonesia Semarang",
            "Jl. Tugu Wijaya III No.5, Randu Garut, Kec. Tugu, Kota Semarang, Jawa Tengah 50181",
            "Semarang",
            -6.9652793950880145m,
            110.33266184410834m
        ),
        (
            "Formulatrix Bandung Innovation Lab",
            "Jl. Dr. Djunjunan No.2, Sukawarna, Kec. Sukajadi, Kota Bandung, Jawa Barat 40164",
            "Bandung",
            -6.891822383058736m,
            107.58087749836632m
        )
    ];

    private readonly AppDbContext _context;
    private readonly ILogger<OfficeDataSeeder> _logger;

    public OfficeDataSeeder(AppDbContext context, ILogger<OfficeDataSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        var existingNames = await _context.Offices
            .IgnoreQueryFilters()
            .Select(o => o.Name)
            .ToListAsync();

        var existingNameSet = existingNames.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var now = DateTime.UtcNow;

        var officesToAdd = DefaultOffices
            .Where(o => !existingNameSet.Contains(o.Name))
            .Select(o => new Office
            {
                Id = Guid.NewGuid(),
                Name = o.Name,
                Address = o.Address,
                City = o.City,
                Latitude = o.Latitude,
                Longitude = o.Longitude,
                IsActive = true,
                CreatedAt = now
            })
            .ToList();

        if (officesToAdd.Count == 0)
        {
            _logger.LogInformation("Office master data is already seeded.");
            return;
        }

        await _context.Offices.AddRangeAsync(officesToAdd);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Seeded {Count} default offices.", officesToAdd.Count);
    }
}
