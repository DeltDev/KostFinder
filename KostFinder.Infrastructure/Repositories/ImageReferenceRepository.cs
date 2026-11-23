using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Infrastructure.Repositories;

/// <summary>
/// Reads every image path a stored row still points at, across the kost, room and review photo tables.
/// </summary>
public class ImageReferenceRepository(AppDbContext context) : IImageReferenceRepository
{
    public async Task<IReadOnlyCollection<string>> GetAllReferencedImagePathsAsync(
        CancellationToken cancellationToken = default)
    {
        var kostImages = await context.KostImages
            .AsNoTracking()
            .Select(image => new { image.ImagePath, image.ThumbnailPath })
            .ToListAsync(cancellationToken);

        var roomImages = await context.RoomImages
            .AsNoTracking()
            .Select(image => new { image.ImagePath, image.ThumbnailPath })
            .ToListAsync(cancellationToken);

        var reviewImages = await context.ReviewImages
            .AsNoTracking()
            .Select(image => new { image.ImagePath, image.ThumbnailPath })
            .ToListAsync(cancellationToken);

        var referenced = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var image in kostImages)
        {
            AddIfPresent(referenced, image.ImagePath);
            AddIfPresent(referenced, image.ThumbnailPath);
        }

        foreach (var image in roomImages)
        {
            AddIfPresent(referenced, image.ImagePath);
            AddIfPresent(referenced, image.ThumbnailPath);
        }

        foreach (var image in reviewImages)
        {
            AddIfPresent(referenced, image.ImagePath);
            AddIfPresent(referenced, image.ThumbnailPath);
        }

        return referenced.ToList();
    }

    private static void AddIfPresent(HashSet<string> referenced, string? path)
    {
        if (!string.IsNullOrWhiteSpace(path))
        {
            referenced.Add(path.Trim());
        }
    }
}
