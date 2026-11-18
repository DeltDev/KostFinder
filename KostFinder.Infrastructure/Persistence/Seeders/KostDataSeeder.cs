using KostFinder.Application.Common.Helpers;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KostFinder.Infrastructure.Persistence.Seeders;

public class KostDataSeeder(
    AppDbContext context,
    ILogger<KostDataSeeder> logger
)
{
    private record RoomSeedDefinition(
        string Name,
        int AvailableRooms,
        decimal PriceMonthly,
        decimal? Length,
        decimal? Width,
        string Description,
        string[] FacilityNames
    );

    private record ImageSeedDefinition(
        string ImagePath,
        string ThumbnailPath,
        string Caption,
        int DisplayOrder
    );

    private record KostSeedDefinition(
        string Name,
        string Description,
        KostType Type,
        string Address,
        decimal Latitude,
        decimal Longitude,
        string GmapsUrl,
        decimal BasePriceMonthly,
        string ContactName,
        string ContactNumber,
        PublicationStatus Status,
        string? OwnerEmail,
        string[] FacilityNames,
        RoomSeedDefinition[] Rooms,
        ImageSeedDefinition[] Images
    );

    private static readonly KostSeedDefinition[] DefaultKosts =
    [
        new(
            "Kost Griya Formulatrix Asri",
            "Kost modern dan nyaman tepat di dekat pabrik Formulatrix Salatiga. Dilengkapi dengan fasilitas bersama lengkap, Wi-Fi cepat, area parkir, dan keamanan terjaga.",
            KostType.Mixed,
            "Jl. Soekarno Hatta No. 42, Cebongan, Argomulyo, Salatiga",
            -7.357800m,
            110.513500m,
            "https://maps.google.com/?q=-7.357800,110.513500",
            1250000m,
            "Budi Santoso",
            "081234567890",
            PublicationStatus.Public,
            "kostowner@kostfinder.com",
            ["Wi-Fi", "Parkir Mobil", "Parkir Motor", "Akses 24 Jam", "CCTV", "Dapur Bersama"],
            [
                new(
                    "Kamar Standard",
                    2,
                    1250000m,
                    3.5m,
                    3.0m,
                    "Kamar nyaman dengan kasur springbed dan meja kerja.",
                    ["Kasur", "Lemari", "Meja Kerja"]
                ),
                new(
                    "Kamar Deluxe AC",
                    1,
                    1600000m,
                    4.0m,
                    3.5m,
                    "",
                    ["Kamar Mandi Dalam", "AC", "Kasur", "Lemari", "Meja Kerja", "Pemanas Air"]
                )
            ],
            [
                new(
                    "https://images.unsplash.com/photo-1522771739844-6a9f6d5f14af?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1522771739844-6a9f6d5f14af?auto=format&fit=crop&w=300&q=80",
                    "Tampak Depan Properti",
                    0
                ),
                new(
                    "https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?auto=format&fit=crop&w=300&q=80",
                    "Area Kamar & Tempat Tidur",
                    1
                )
            ]
        ),
        new(
            "Kost Putri Melati Cantika",
            "Kost khusus putri yang asri, bersih, dan aman dengan penjagaan CCTV 24 jam. Suasana tenang sangat cocok untuk karyawati Formulatrix.",
            KostType.Female,
            "Jl. Noborejo Indah RT 02/RW 04, Argomulyo, Salatiga",
            -7.362100m,
            110.517200m,
            "https://maps.google.com/?q=-7.362100,110.517200",
            850000m,
            "Siti Rahayu",
            "082134567891",
            PublicationStatus.Public,
            "kostowner@kostfinder.com",
            ["Wi-Fi", "Dapur Bersama", "CCTV", "Akses 24 Jam", "Kulkas", "Mesin Cuci", "Jam Malam"],
            [
                new(
                    "Kamar Tipe Melati",
                    3,
                    850000m,
                    3.0m,
                    3.0m,
                    "Kamar single bersih dengan jendela sirkulasi udara baik.",
                    ["Kamar Mandi Dalam", "Kasur", "Lemari"]
                )
            ],
            [
                new(
                    "https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?auto=format&fit=crop&w=300&q=80",
                    "Kamar Tidur Nyaman",
                    0
                )
            ]
        ),
        new(
            "Kost Putra Garuda Perkasa",
            "Kost putra strategis dengan akses 24 jam dan parkir motor yang luas. Dekat dengan jalur utama dan fasilitas umum.",
            KostType.Male,
            "Jl. Veteran No. 18, Cebongan, Argomulyo, Salatiga",
            -7.350200m,
            110.509800m,
            "https://maps.google.com/?q=-7.350200,110.509800",
            900000m,
            "Agus Pratama",
            "085234567892",
            PublicationStatus.Public,
            "kostowner@kostfinder.com",
            ["Wi-Fi", "Akses 24 Jam", "Parkir Motor", "Ruang Tamu", "Boleh Merokok"],
            [
                new(
                    "Kamar Superior Putra",
                    4,
                    900000m,
                    3.5m,
                    3.0m,
                    "",
                    ["Kamar Mandi Dalam", "Kasur", "Lemari", "Meja Kerja"]
                )
            ],
            [
                new(
                    "https://images.unsplash.com/photo-1540518614846-7ede433c4ef3?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1540518614846-7ede433c4ef3?auto=format&fit=crop&w=300&q=80",
                    "Kamar Putra Minimalis",
                    0
                )
            ]
        ),
        new(
            "Kost Mahkota Semarang Tugu",
            "Kost eksklusif dekat kawasan industri Tugu Wijaya Semarang. Fasilitas bersama lengkap dengan dapur bersama, kulkas, keamanan 24 jam, dan parkir mobil terlindung kanopi.",
            KostType.Mixed,
            "Jl. Walisongo No. 88, Randu Garut, Tugu, Kota Semarang",
            -6.968500m,
            110.334200m,
            "https://maps.google.com/?q=-6.968500,110.334200",
            1500000m,
            "Hendro Wijaya",
            "081398765432",
            PublicationStatus.Public,
            "admin@kostfinder.com",
            ["Wi-Fi", "Parkir Mobil", "Parkir Motor", "Keamanan 24 Jam", "CCTV", "Dapur Bersama", "Kulkas"],
            [
                new(
                    "Studio Executive",
                    2,
                    1500000m,
                    4.0m,
                    4.0m,
                    "Kamar studio lengkap dengan AC, meja kerja ergonomis, dan water heater.",
                    ["Kamar Mandi Dalam", "AC", "Kasur", "Lemari", "Meja Kerja", "Pemanas Air"]
                )
            ],
            [
                new(
                    "https://images.unsplash.com/photo-1595526114035-0d45ed16cfbf?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1595526114035-0d45ed16cfbf?auto=format&fit=crop&w=300&q=80",
                    "Studio Kamar Tidur",
                    0
                )
            ]
        ),
        new(
            "Kost Pasteur Inovasi Bandung",
            "Hunian strategis di kawasan Pasteur Bandung, hanya beberapa menit jalan kaki ke Formulatrix Bandung Innovation Lab.",
            KostType.Mixed,
            "Jl. Djunjunan Dalam No. 15, Sukawarna, Sukajadi, Kota Bandung",
            -6.894200m,
            107.583500m,
            "https://maps.google.com/?q=-6.894200,107.583500",
            1750000m,
            "Rina Kusuma",
            "081122334455",
            PublicationStatus.Public,
            "kostowner@kostfinder.com",
            ["Wi-Fi", "Dapur Bersama", "Kulkas", "Mesin Cuci", "Akses 24 Jam", "Ruang Tamu", "Guest Allowed"],
            [
                new(
                    "Deluxe Single",
                    3,
                    1750000m,
                    3.5m,
                    3.5m,
                    "",
                    ["Kamar Mandi Dalam", "AC", "Kasur", "Lemari", "Meja Kerja"]
                )
            ],
            [
                new(
                    "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?auto=format&fit=crop&w=300&q=80",
                    "Ruang Kamar Scandinavian",
                    0
                )
            ]
        ),
        new(
            "Kost Cebongan Indah Private",
            "Properti baru sedang dalam tahap penyelesaian renovasi kamar dan fasilitas umum di Cebongan Salatiga.",
            KostType.Mixed,
            "Jl. Cebongan Raya No. 5, Argomulyo, Salatiga",
            -7.356100m,
            110.515000m,
            "https://maps.google.com/?q=-7.356100,110.515000",
            1100000m,
            "Tri Wahyuni",
            "087812345678",
            PublicationStatus.Private,
            null,
            ["Wi-Fi", "Parkir Motor", "Akses 24 Jam"],
            [
                new(
                    "Kamar Prototype",
                    0,
                    1100000m,
                    3.0m,
                    3.0m,
                    "",
                    ["Kasur"]
                )
            ],
            [
                new(
                    "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?auto=format&fit=crop&w=300&q=80",
                    "Gedung Properti",
                    0
                )
            ]
        ),
        new(
            "Kost Lawas Cebongan Nonaktif",
            "Properti ini berada dalam status private dan tidak lagi menerima penghuni baru.",
            KostType.Male,
            "Jl. Soekarno Hatta No. 99, Argomulyo, Salatiga",
            -7.360000m,
            110.510000m,
            "https://maps.google.com/?q=-7.360000,110.510000",
            700000m,
            "Bambang Sudiro",
            "089912345678",
            PublicationStatus.Private,
            "kostowner@kostfinder.com",
            ["Parkir Motor", "Akses 24 Jam"],
            [
                new(
                    "Kamar Standar Lama",
                    0,
                    700000m,
                    3.0m,
                    2.5m,
                    "Kamar standar sederhana tanpa perabotan tambahan.",
                    ["Kasur", "Lemari"]
                )
            ],
            [
                new(
                    "https://images.unsplash.com/photo-1522771739844-6a9f6d5f14af?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1522771739844-6a9f6d5f14af?auto=format&fit=crop&w=300&q=80",
                    "Arsip Foto Properti",
                    0
                )
            ]
        )
    ];

    public async Task SeedAsync()
    {
        var existingNames = await context.KostProperties
            .IgnoreQueryFilters()
            .Select(k => k.Name)
            .ToListAsync();

        var existingNameSet = existingNames.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var kostsToSeed = DefaultKosts
            .Where(k => !existingNameSet.Contains(k.Name))
            .ToList();

        if (kostsToSeed.Count == 0)
        {
            logger.LogInformation("Kost properties master data is already seeded.");
            return;
        }

        var users = await context.Users
            .IgnoreQueryFilters()
            .Select(u => new { u.Id, u.Email })
            .ToListAsync();

        var userEmailToIdMap = users
            .Where(u => !string.IsNullOrEmpty(u.Email))
            .ToDictionary(u => u.Email!, u => u.Id, StringComparer.OrdinalIgnoreCase);

        var facilities = await context.Facilities.ToListAsync();
        var facilityMap = facilities.ToDictionary(f => f.Name, f => f, StringComparer.OrdinalIgnoreCase);

        var activeOffices = await context.Offices
            .Where(o => o.IsActive)
            .ToListAsync();

        var now = DateTime.UtcNow;

        foreach (var def in kostsToSeed)
        {
            var kostId = Guid.NewGuid();
            Guid? ownerId = null;
            if (def.OwnerEmail != null && userEmailToIdMap.TryGetValue(def.OwnerEmail, out var mappedOwnerId))
            {
                ownerId = mappedOwnerId;
            }

            Guid? creatorId = ownerId;
            if (!creatorId.HasValue && userEmailToIdMap.TryGetValue("admin@kostfinder.com", out var adminId))
            {
                creatorId = adminId;
            }

            var kost = new KostProperty
            {
                Id = kostId,
                OwnerId = ownerId,
                Name = def.Name,
                Description = def.Description,
                Type = def.Type,
                Address = def.Address,
                Latitude = def.Latitude,
                Longitude = def.Longitude,
                GmapsUrl = def.GmapsUrl,
                BasePriceMonthly = def.BasePriceMonthly,
                ContactName = def.ContactName,
                ContactNumber = def.ContactNumber,
                Status = def.Status,
                CreatedByUserId = creatorId,
                CreatedAt = now
            };

            foreach (var roomDef in def.Rooms)
            {
                var room = new Room
                {
                    Id = Guid.NewGuid(),
                    KostId = kostId,
                    Name = roomDef.Name,
                    AvailableRooms = roomDef.AvailableRooms,
                    PriceMonthly = roomDef.PriceMonthly,
                    Length = roomDef.Length,
                    Width = roomDef.Width,
                    Description = roomDef.Description,
                    CreatedAt = now
                };

                foreach (var facilityName in roomDef.FacilityNames)
                {
                    if (facilityMap.TryGetValue(facilityName, out var facility) &&
                        facility.Category == FacilityCategory.Room)
                    {
                        room.RoomFacilities.Add(new RoomFacility
                        {
                            RoomId = room.Id,
                            FacilityId = facility.Id
                        });
                    }
                    else if (facility != null && facility.Category != FacilityCategory.Room)
                    {
                        logger.LogWarning(
                            "Facility '{FacilityName}' has category '{Category}' and cannot be assigned to Room '{RoomName}'.",
                            facilityName,
                            facility.Category,
                            roomDef.Name);
                    }
                }

                kost.Rooms.Add(room);
            }

            foreach (var imageDef in def.Images)
            {
                kost.Images.Add(new KostImage
                {
                    Id = Guid.NewGuid(),
                    KostId = kostId,
                    ImagePath = imageDef.ImagePath,
                    ThumbnailPath = imageDef.ThumbnailPath,
                    Caption = imageDef.Caption,
                    DisplayOrder = imageDef.DisplayOrder
                });
            }

            foreach (var facilityName in def.FacilityNames)
            {
                if (facilityMap.TryGetValue(facilityName, out var facility) &&
                    facility.Category != FacilityCategory.Room)
                {
                    kost.KostFacilities.Add(new KostFacility
                    {
                        KostId = kostId,
                        FacilityId = facility.Id
                    });
                }
                else if (facility != null && facility.Category == FacilityCategory.Room)
                {
                    logger.LogWarning(
                        "Facility '{FacilityName}' is a Room-category facility and cannot be assigned to Kost '{KostName}'.",
                        facilityName,
                        def.Name);
                }
            }

            if (activeOffices.Count > 0)
            {
                var officeDistances = KostOfficeDistanceHelper.BuildForKost(
                    kostId,
                    def.Latitude,
                    def.Longitude,
                    activeOffices,
                    now
                );

                foreach (var dist in officeDistances)
                {
                    kost.KostOfficeDistances.Add(dist);
                }
            }

            await context.KostProperties.AddAsync(kost);
        }

        await context.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} default kost properties.", kostsToSeed.Count);
    }
}
