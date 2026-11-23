using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using KostFinder.Application.Common.Helpers;
using KostFinder.Application.DTOs.Files;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KostFinder.Infrastructure.Persistence.Seeders;

/// <summary>
///     Seeds users, kosts and reviews from the JSON files under the configured seed root. This is the
///     alternative to the code-based Identity/Kost/Review seeders – Program.cs runs exactly one of them.
///     Facility and office master data is still seeded by the shared seeders before this runs.
/// </summary>
[SuppressMessage("ReSharper", "ClassNeverInstantiated.Local", Justification = "Seed DTOs are deserialized by System.Text.Json.")]
public class JsonDataSeeder(
    AppDbContext context,
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole<Guid>> roleManager,
    IFileStorageService fileStorageService,
    HttpClient httpClient,
    ILogger<JsonDataSeeder> logger)
{
    private const string KostImageCategory = "kosts";
    private const string RoomImageCategory = "rooms";
    private const string ReviewImageCategory = "reviews";

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public async Task SeedAsync(string jsonRoot, CancellationToken cancellationToken = default)
    {
        var root = Path.GetFullPath(jsonRoot);

        await SeedUsersAsync(root, cancellationToken);
        await SeedKostsAsync(root, cancellationToken);
        await SeedReviewsAsync(root, cancellationToken);
    }

    private static async Task<T[]> LoadArrayAsync<T>(
        string root,
        string fileName,
        string propertyName,
        CancellationToken cancellationToken)
    {
        var filePath = Path.Combine(root, fileName);
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Seed file '{fileName}' was not found under '{root}'.", filePath);

        await using var stream = File.OpenRead(filePath);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        if (!document.RootElement.TryGetProperty(propertyName, out var array) ||
            array.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException($"Seed file '{fileName}' must contain a '{propertyName}' array.");

        return array.Deserialize<T[]>(JsonOptions) ?? [];
    }

    private async Task SeedUsersAsync(string root, CancellationToken cancellationToken)
    {
        var users = await LoadArrayAsync<SeedUser>(root, "Users.json", "users", cancellationToken);

        foreach (var roleName in Enum.GetNames<UserRole>())
        {
            if (await roleManager.RoleExistsAsync(roleName))
                continue;

            var result = await roleManager.CreateAsync(new IdentityRole<Guid>
            {
                Name = roleName,
                NormalizedName = roleName.ToUpperInvariant()
            });
            if (!result.Succeeded)
                logger.LogError("Failed to create role '{Role}': {Errors}", roleName,
                    string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        foreach (var seed in users)
        {
            if (!Enum.TryParse<UserRole>(seed.Role, true, out var role))
                throw new InvalidDataException($"Unknown role '{seed.Role}' for user '{seed.Email}' in Users.json.");

            var roleName = role.ToString();
            var existing = await userManager.FindByEmailAsync(seed.Email);
            if (existing is not null)
            {
                if (!await userManager.IsInRoleAsync(existing, roleName))
                {
                    var added = await userManager.AddToRoleAsync(existing, roleName);
                    if (!added.Succeeded)
                        logger.LogError("Failed to assign role '{Role}' to '{Email}': {Errors}", roleName, seed.Email,
                            string.Join(", ", added.Errors.Select(e => e.Description)));
                }

                continue;
            }

            var normalized = seed.Email.Trim().ToUpperInvariant();
            if (await context.Users.IgnoreQueryFilters().AnyAsync(
                    u => u.NormalizedEmail == normalized || u.NormalizedUserName == normalized,
                    cancellationToken))
            {
                logger.LogInformation("Seed user '{Email}' is soft-deleted; skipping recreation.", seed.Email);
                continue;
            }

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = seed.Email,
                Email = seed.Email,
                FullName = seed.FullName,
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };

            var created = await userManager.CreateAsync(user, seed.Password);
            if (!created.Succeeded)
            {
                logger.LogError("Failed to create user '{Email}': {Errors}", seed.Email,
                    string.Join(", ", created.Errors.Select(e => e.Description)));
                continue;
            }

            var assigned = await userManager.AddToRoleAsync(user, roleName);
            if (!assigned.Succeeded)
                logger.LogError("Failed to assign role '{Role}' to '{Email}': {Errors}", roleName, seed.Email,
                    string.Join(", ", assigned.Errors.Select(e => e.Description)));
        }

        logger.LogInformation("Processed {Count} users from JSON.", users.Length);
    }

    private async Task SeedKostsAsync(string root, CancellationToken cancellationToken)
    {
        var curated = await LoadArrayAsync<SeedKost>(root, "CuratedKosts.json", "kosts", cancellationToken);
        var discovered = await LoadArrayAsync<SeedKost>(root, "DiscoveredKosts.json", "kosts", cancellationToken);
        var definitions = curated.Concat(discovered).ToArray();

        var existingNames = await context.KostProperties
            .IgnoreQueryFilters()
            .Select(k => k.Name)
            .ToListAsync(cancellationToken);
        var seen = existingNames.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var toSeed = definitions.Where(def => seen.Add(def.Name)).ToList();

        if (toSeed.Count == 0)
        {
            logger.LogInformation("Kost data from JSON is already seeded.");
            return;
        }

        var users = await context.Users
            .IgnoreQueryFilters()
            .Select(u => new { u.Id, u.Email })
            .ToListAsync(cancellationToken);
        var userIds = users
            .Where(u => !string.IsNullOrEmpty(u.Email))
            .ToDictionary(u => u.Email!, u => u.Id, StringComparer.OrdinalIgnoreCase);
        userIds.TryGetValue("admin@kostfinder.com", out var fallbackCreatorId);

        var facilityMap = (await context.Facilities.ToListAsync(cancellationToken))
            .ToDictionary(f => f.Name, f => f, StringComparer.OrdinalIgnoreCase);
        var activeOffices = await context.Offices
            .Where(o => o.IsActive)
            .ToListAsync(cancellationToken);

        var uploadedImages = new Dictionary<string, ImagePathPairDto>(StringComparer.OrdinalIgnoreCase);
        var now = DateTime.UtcNow;

        foreach (var def in toSeed)
        {
            if (!Enum.TryParse<KostType>(def.Type, true, out var type))
                throw new InvalidDataException($"Kost '{def.Name}' has unknown type '{def.Type}'.");
            if (!Enum.TryParse<PublicationStatus>(def.Status, true, out var status))
                throw new InvalidDataException($"Kost '{def.Name}' has unknown status '{def.Status}'.");

            Guid? ownerId = null;
            if (def.OwnerEmail is not null)
            {
                if (userIds.TryGetValue(def.OwnerEmail, out var mappedOwnerId))
                    ownerId = mappedOwnerId;
                else
                    logger.LogWarning("Owner '{Email}' for kost '{Name}' was not found; leaving owner empty.",
                        def.OwnerEmail, def.Name);
            }

            var rooms = def.Rooms ?? [];
            var kost = new KostProperty
            {
                Id = Guid.NewGuid(),
                OwnerId = ownerId,
                Name = def.Name,
                Description = def.Description,
                Type = type,
                Address = def.Address,
                Latitude = def.Latitude,
                Longitude = def.Longitude,
                GmapsUrl = def.GmapsUrl,
                BasePriceMonthly = rooms.Length > 0 ? rooms.Min(r => r.PriceMonthly) : 0m,
                ContactName = def.ContactName,
                ContactNumber = NormalizeContactNumber(def.ContactNumber),
                Status = status,
                CreatedByUserId = ownerId ?? fallbackCreatorId,
                CreatedAt = now
            };

            foreach (var roomDef in rooms)
            {
                var room = new Room
                {
                    Id = Guid.NewGuid(),
                    KostId = kost.Id,
                    Name = roomDef.Name,
                    AvailableRooms = roomDef.AvailableRooms,
                    PriceMonthly = roomDef.PriceMonthly,
                    Length = roomDef.Length,
                    Width = roomDef.Width,
                    Description = roomDef.Description ?? string.Empty,
                    CreatedAt = now
                };

                foreach (var facilityName in roomDef.FacilityNames ?? [])
                {
                    facilityMap.TryGetValue(facilityName, out var facility);
                    if (facility is not null && facility.Category == FacilityCategory.Room)
                        room.RoomFacilities.Add(new RoomFacility { RoomId = room.Id, FacilityId = facility.Id });
                    else if (facility is not null)
                        logger.LogWarning(
                            "Facility '{FacilityName}' has category '{Category}' and cannot be assigned to Room '{RoomName}'.",
                            facilityName, facility.Category, roomDef.Name);
                }

                foreach (var imageDef in roomDef.Images ?? [])
                {
                    var stored = await ImportImageAsync(root, imageDef.Path, RoomImageCategory, uploadedImages,
                        cancellationToken);
                    if (stored is null)
                        continue;

                    room.Images.Add(new RoomImage
                    {
                        Id = Guid.NewGuid(),
                        RoomId = room.Id,
                        ImagePath = stored.ImagePath,
                        ThumbnailPath = stored.ThumbnailPath,
                        Caption = imageDef.Caption,
                        DisplayOrder = imageDef.DisplayOrder
                    });
                }

                kost.Rooms.Add(room);
            }

            foreach (var imageDef in def.Images ?? [])
            {
                var stored = await ImportImageAsync(root, imageDef.Path, KostImageCategory, uploadedImages,
                    cancellationToken);
                if (stored is null)
                    continue;

                kost.Images.Add(new KostImage
                {
                    Id = Guid.NewGuid(),
                    KostId = kost.Id,
                    ImagePath = stored.ImagePath,
                    ThumbnailPath = stored.ThumbnailPath,
                    Caption = imageDef.Caption,
                    DisplayOrder = imageDef.DisplayOrder
                });
            }

            foreach (var facilityName in def.FacilityNames ?? [])
            {
                facilityMap.TryGetValue(facilityName, out var facility);
                if (facility is not null && facility.Category != FacilityCategory.Room)
                    kost.KostFacilities.Add(new KostFacility { KostId = kost.Id, FacilityId = facility.Id });
                else if (facility is not null)
                    logger.LogWarning(
                        "Facility '{FacilityName}' is a Room-category facility and cannot be assigned to Kost '{KostName}'.",
                        facilityName, def.Name);
            }

            foreach (var distance in KostOfficeDistanceHelper.BuildForKost(
                         kost.Id, def.Latitude, def.Longitude, activeOffices, now))
                kost.KostOfficeDistances.Add(distance);

            await context.KostProperties.AddAsync(kost, cancellationToken);
        }

        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded {Count} kosts from JSON.", toSeed.Count);
    }

    private async Task SeedReviewsAsync(string root, CancellationToken cancellationToken)
    {
        var reviews = await LoadArrayAsync<SeedReview>(root, "Reviews.json", "reviews", cancellationToken);
        var kostNames = reviews.Select(r => r.KostName).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        var kosts = (await context.KostProperties
                .Where(k => kostNames.Contains(k.Name))
                .ToListAsync(cancellationToken))
            .ToDictionary(k => k.Name, StringComparer.OrdinalIgnoreCase);
        var authors = (await context.Users
                .Where(u => u.Email != null)
                .ToListAsync(cancellationToken))
            .ToDictionary(u => u.Email!, StringComparer.OrdinalIgnoreCase);
        var existing = await context.Reviews
            .Select(r => new { r.KostId, r.UserId, r.Comment })
            .ToListAsync(cancellationToken);
        var uploadedImages = new Dictionary<string, ImagePathPairDto>(StringComparer.OrdinalIgnoreCase);
        var toAdd = new List<Review>();

        foreach (var seed in reviews)
        {
            if (!kosts.TryGetValue(seed.KostName, out var kost))
            {
                logger.LogWarning("Skipping seed review: kost '{Name}' was not found.", seed.KostName);
                continue;
            }

            if (!authors.TryGetValue(seed.AuthorEmail, out var author))
            {
                logger.LogWarning("Skipping seed review: author '{Email}' was not found.", seed.AuthorEmail);
                continue;
            }

            if (existing.Any(r => r.KostId == kost.Id && r.UserId == author.Id && r.Comment == seed.Comment))
                continue;

            ValidateRating(seed.Rating, nameof(SeedReview.Rating), seed.KostName);
            ValidateRating(seed.CleanlinessRating, nameof(SeedReview.CleanlinessRating), seed.KostName);
            ValidateRating(seed.SafetyRating, nameof(SeedReview.SafetyRating), seed.KostName);

            var review = new Review
            {
                Id = Guid.NewGuid(),
                KostId = kost.Id,
                UserId = author.Id,
                Rating = seed.Rating,
                CleanlinessRating = seed.CleanlinessRating,
                SafetyRating = seed.SafetyRating,
                Comment = seed.Comment,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var image in seed.Images ?? [])
            {
                var stored = await ImportImageAsync(root, image.Path, ReviewImageCategory, uploadedImages,
                    cancellationToken);
                if (stored is null)
                    throw new InvalidDataException($"Review image '{image.Path}' could not be imported.");

                review.Images.Add(new ReviewImage
                {
                    Id = Guid.NewGuid(),
                    ReviewId = review.Id,
                    ImagePath = stored.ImagePath,
                    ThumbnailPath = stored.ThumbnailPath,
                    Caption = image.Caption
                });
            }

            toAdd.Add(review);
        }

        if (toAdd.Count == 0)
        {
            logger.LogInformation("Review data from JSON is already seeded.");
            return;
        }

        await context.Reviews.AddRangeAsync(toAdd, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded {Count} reviews from JSON.", toAdd.Count);
    }

    private async Task<ImagePathPairDto?> ImportImageAsync(
        string root,
        string source,
        string category,
        Dictionary<string, ImagePathPairDto> uploadedImages,
        CancellationToken cancellationToken)
    {
        var cacheKey = $"{category}:{source}";
        if (uploadedImages.TryGetValue(cacheKey, out var cached))
            return cached;

        using var response = Uri.TryCreate(source, UriKind.Absolute, out var uri) &&
                             (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            ? await httpClient.GetAsync(source, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            : null;

        Stream content;
        if (response is not null)
        {
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Seed image '{Source}' could not be downloaded: {StatusCode}.", source,
                    response.StatusCode);
                return null;
            }

            content = await response.Content.ReadAsStreamAsync(cancellationToken);
        }
        else
        {
            var filePath = ResolveAssetPath(root, source);
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Seed image '{source}' was not found.", filePath);

            content = File.OpenRead(filePath);
        }

        if (!content.CanSeek)
        {
            var buffered = new MemoryStream();
            await content.CopyToAsync(buffered, cancellationToken);
            buffered.Position = 0;
            await content.DisposeAsync();
            content = buffered;
        }

        await using (content)
        {
            try
            {
                // Several seed files carry a .jpg name but contain PNG bytes. Storage validates the
                // decoded format against the declared one, so use the real bytes, not the file name.
                var (contentType, extension) = await DetectImageFormatAsync(content, source, cancellationToken);
                var saved = await fileStorageService.SaveFileAsync(
                    new FileUploadRequest(content, $"seed-image{extension}", contentType, category),
                    cancellationToken);
                if (!saved.IsSuccess || saved.Data is null)
                {
                    logger.LogWarning("Seed image '{Source}' could not be stored: {Message}", source,
                        saved.Message);
                    return null;
                }

                // Every seeded photo is stored for good. Leaving a review photo under temp staging would let
                // the scheduled cleanup delete a file the seeded row still points at.
                var promoted = await fileStorageService.PromoteTempImagesAsync(
                    category,
                    [new ImagePathPairDto(saved.Data.Url, saved.Data.ThumbnailUrl)],
                    cancellationToken);
                if (!promoted.IsSuccess || promoted.Data is null || promoted.Data.Count == 0)
                {
                    logger.LogWarning(
                        "Seed image '{Source}' could not be promoted to permanent storage: {Message}", source,
                        promoted.Message);
                    return null;
                }

                var permanent = promoted.Data[0];
                uploadedImages[cacheKey] = permanent;
                return permanent;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or HttpRequestException)
            {
                logger.LogWarning(ex, "Seed image '{Source}' could not be imported.", source);
                return null;
            }
        }
    }

    private static string ResolveAssetPath(string root, string relativePath)
    {
        var normalized = relativePath.Replace('/', Path.DirectorySeparatorChar)
            .Replace('\\', Path.DirectorySeparatorChar);
        var fullPath = Path.GetFullPath(Path.Combine(root, normalized));
        var rootFullPath = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));

        if (!fullPath.StartsWith(rootFullPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(fullPath, rootFullPath, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"Seed image path '{relativePath}' points outside the seed root.");

        return fullPath;
    }

    private static void ValidateRating(int? value, string field, string kostName)
    {
        if (value is < 1 or > 5)
            throw new InvalidDataException($"Review for '{kostName}' has invalid {field} '{value}'; expected 1-5.");
    }

    private static string NormalizeContactNumber(string contactNumber)
    {
        var value = contactNumber.Trim();
        if (value.StartsWith('0'))
            return "62" + value[1..];
        return value.StartsWith("+62") ? value[1..] : value;
    }

    private static async Task<(string ContentType, string Extension)> DetectImageFormatAsync(
        Stream content,
        string source,
        CancellationToken cancellationToken)
    {
        var header = new byte[12];
        var read = await content.ReadAsync(header, cancellationToken);
        content.Position = 0;

        var extension = Path.GetExtension(source).ToLowerInvariant();
        return read switch
        {
            >= 8 when header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E &&
                      header[3] == 0x47 && header[4] == 0x0D && header[5] == 0x0A &&
                      header[6] == 0x1A && header[7] == 0x0A => ("image/png", ".png"),
            >= 3 when header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF =>
                ("image/jpeg", ".jpg"),
            >= 12 when header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 &&
                       header[3] == 0x46 && header[8] == 0x57 && header[9] == 0x45 &&
                       header[10] == 0x42 && header[11] == 0x50 => ("image/webp", ".webp"),
            _ => (ContentTypeFor(extension), extension)
        };
    }

    private static string ContentTypeFor(string extension)
    {
        return extension switch
        {
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "image/jpeg"
        };
    }

    private sealed record SeedUser(string Email, string Password, string FullName, string Role);

    private sealed record SeedImage(string Path, string Caption, int DisplayOrder);

    private sealed record SeedRoom(
        string Name,
        int AvailableRooms,
        decimal PriceMonthly,
        decimal? Length,
        decimal? Width,
        string? Description,
        string[]? FacilityNames,
        SeedImage[]? Images
    );

    private sealed record SeedKost(
        string? OwnerEmail,
        string Name,
        string Description,
        string Type,
        string Address,
        decimal Latitude,
        decimal Longitude,
        string GmapsUrl,
        string ContactName,
        string ContactNumber,
        string Status,
        string[]? FacilityNames,
        SeedRoom[]? Rooms,
        SeedImage[]? Images
    );

    private sealed record SeedReviewImage(string Path, string Caption);

    private sealed record SeedReview(
        string KostName,
        string AuthorEmail,
        int Rating,
        int? CleanlinessRating,
        int? SafetyRating,
        string Comment,
        SeedReviewImage[]? Images
    );
}