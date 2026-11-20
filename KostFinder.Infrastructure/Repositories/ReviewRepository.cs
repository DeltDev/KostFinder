using KostFinder.Application.Common.Models;
using KostFinder.Application.DTOs.Dashboard;
using KostFinder.Application.DTOs.Reviews;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Infrastructure.Repositories;

public class ReviewRepository(AppDbContext context) : IReviewRepository
{
    public Task<PagedResult<ReviewDto>> GetPagedAsync(
        ReviewQueryDto query,
        Guid? ownerId = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        return PageAsync(ApplyFilters(context.Reviews.AsNoTracking(), query, ownerId), query, cancellationToken);
    }

    public Task<PagedResult<ReviewDto>> GetPagedSelfAsync(
        Guid selfId,
        ReviewQueryDto query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        // The author comes from the token, so it is added as a hard scope that the request filters can only narrow.
        var reviews = context.Reviews.AsNoTracking().Where(review => review.UserId == selfId);

        return PageAsync(ApplyFilters(reviews, query, ownerId: null), query, cancellationToken);
    }

    private async Task<PagedResult<ReviewDto>> PageAsync(
        IQueryable<Review> reviews,
        ReviewQueryDto query,
        CancellationToken cancellationToken)
    {
        var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
        var totalCount = await reviews.CountAsync(cancellationToken);

        var items = await ProjectToDto(
                reviews
                    .OrderByDescending(review => review.CreatedAt)
                    .ThenBy(review => review.Id)
                    .Skip((pageNumber - 1) * query.PageSize)
                    .Take(query.PageSize))
            .ToListAsync(cancellationToken);

        return new PagedResult<ReviewDto>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    public Task<int> CountLowRatedSinceAsync(
        int maxRating,
        DateTime since,
        CancellationToken cancellationToken = default)
    {
        return context.Reviews
            .AsNoTracking()
            .CountAsync(
                review => review.Rating <= maxRating && review.CreatedAt >= since,
                cancellationToken);
    }

    public async Task<IReadOnlyList<ReviewDto>> GetRecentLowRatedAsync(
        int maxRating,
        DateTime since,
        int limit,
        CancellationToken cancellationToken = default)
    {
        return await ProjectToDto(
                context.Reviews
                    .AsNoTracking()
                    .Where(review => review.Rating <= maxRating && review.CreatedAt >= since)
                    .OrderByDescending(review => review.CreatedAt)
                    .ThenBy(review => review.Id)
                    .Take(limit)
            )
            .ToListAsync(cancellationToken);
    }

    public async Task<OwnerDashboardReviewStatsDto> GetOwnerReviewStatsAsync(
        Guid ownerId,
        CancellationToken cancellationToken = default)
    {
        var reviews = context.Reviews
            .AsNoTracking()
            .Where(review => review.Kost != null && review.Kost.OwnerId == ownerId);

        var reviewCount = await reviews.CountAsync(cancellationToken);
        var averageRating = await reviews
            .Select(review => (double?)review.Rating)
            .AverageAsync(cancellationToken) ?? 0d;

        return new OwnerDashboardReviewStatsDto(
            ReviewCount: reviewCount,
            AverageRating: Math.Round((decimal)averageRating, 1)
        );
    }

    public async Task<IReadOnlyList<OwnerDashboardReviewDto>> GetRecentByOwnerAsync(
        Guid ownerId,
        int limit,
        CancellationToken cancellationToken = default)
    {
        return await context.Reviews
            .AsNoTracking()
            .Where(review => review.Kost != null && review.Kost.OwnerId == ownerId)
            .OrderByDescending(review => review.CreatedAt)
            .ThenBy(review => review.Id)
            .Take(limit)
            .Select(review => new OwnerDashboardReviewDto(
                review.Id,
                context.Users
                    .Where(user => user.Id == review.UserId)
                    .Select(user => user.FullName)
                    .FirstOrDefault() ?? string.Empty,
                review.Kost != null ? review.Kost.Name : string.Empty,
                review.Rating,
                review.Comment,
                review.CreatedAt
            ))
            .ToListAsync(cancellationToken);
    }

    public async Task<PagedResult<PublicReviewDto>> GetKostReviewsAsync(
        Guid kostId,
        KostReviewQueryDto query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var reviews = ApplySearch(
            context.Reviews.AsNoTracking().Where(review => review.KostId == kostId),
            query.SearchTerm);

        var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
        var totalCount = await reviews.CountAsync(cancellationToken);

        var items = await reviews
            .OrderByDescending(review => review.CreatedAt)
            .ThenBy(review => review.Id)
            .Skip((pageNumber - 1) * KostReviewQueryDto.PageSize)
            .Take(KostReviewQueryDto.PageSize)
            .Select(review => new PublicReviewDto
            {
                Id = review.Id,
                UserName = context.Users
                    .Where(user => user.Id == review.UserId)
                    .Select(user => user.FullName)
                    .FirstOrDefault() ?? string.Empty,
                Rating = review.Rating,
                CleanlinessRating = review.CleanlinessRating,
                SafetyRating = review.SafetyRating,
                Comment = review.Comment,
                Images = review.Images
                    .OrderBy(image => image.Id)
                    .Select(image => new ReviewImageDto
                    {
                        Id = image.Id,
                        ImagePath = image.ImagePath,
                        ThumbnailPath = image.ThumbnailPath,
                        Caption = image.Caption
                    })
                    .ToList(),
                CreatedAt = review.CreatedAt,
                UpdatedAt = review.UpdatedAt
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<PublicReviewDto>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = KostReviewQueryDto.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<bool> KostExistsAsync(Guid kostId, CancellationToken cancellationToken = default)
    {
        return await context.KostProperties
            .AsNoTracking()
            .AnyAsync(kost => kost.Id == kostId, cancellationToken);
    }

    public async Task<KostProperty?> GetKostAsync(Guid kostId, CancellationToken cancellationToken = default)
    {
        return await context.KostProperties
            .AsNoTracking()
            .FirstOrDefaultAsync(kost => kost.Id == kostId, cancellationToken);
    }

    public async Task<Review?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Reviews.FirstOrDefaultAsync(review => review.Id == id, cancellationToken);
    }

    public async Task<bool> TryAddAsync(Review review, CancellationToken cancellationToken = default)
    {
        context.Reviews.Add(review);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException exception) when (IsIdempotencyKeyConflict(exception))
        {
            // Another request with the same key won the race; the row is already there.
            context.Entry(review).State = EntityState.Detached;
            return false;
        }
    }

    public Task<ReviewDto?> GetByIdempotencyKeyAsync(
        Guid userId,
        string idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        return ProjectToDto(
                context.Reviews
                    .AsNoTracking()
                    .Where(review => review.UserId == userId && review.IdempotencyKey == idempotencyKey))
            .FirstOrDefaultAsync(cancellationToken);
    }

    private static bool IsIdempotencyKeyConflict(DbUpdateException exception) =>
        exception.InnerException?.Message.Contains("IdempotencyKey", StringComparison.OrdinalIgnoreCase)
        == true;

    public Task<ReviewDto?> GetReviewDtoAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return ProjectToDto(context.Reviews.AsNoTracking().Where(review => review.Id == id))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<string>> GetStillReferencedImagePathsAsync(
        IReadOnlyCollection<string> imagePaths,
        CancellationToken cancellationToken = default)
    {
        if (imagePaths is null || imagePaths.Count == 0)
        {
            return [];
        }

        var candidates = imagePaths.ToList();

        var stored = await context.ReviewImages
            .AsNoTracking()
            .Where(image => candidates.Contains(image.ImagePath) || candidates.Contains(image.ThumbnailPath))
            .Select(image => new { image.ImagePath, image.ThumbnailPath })
            .ToListAsync(cancellationToken);

        var referenced = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var image in stored)
        {
            referenced.Add(image.ImagePath);
            referenced.Add(image.ThumbnailPath);
        }

        return candidates.Where(referenced.Contains).ToList();
    }

    public Task<Review?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return context.Reviews
            .Include(review => review.Images)
            .FirstOrDefaultAsync(review => review.Id == id, cancellationToken);
    }

    public async Task UpdateAsync(Review review, CancellationToken cancellationToken = default)
    {
        // A photo added to an already tracked review carries a client-generated Guid, so EF guesses it is
        // an existing row and issues an UPDATE that would affect nothing. Ask the database which of the
        // review's photos are genuinely new and insert those instead.
        foreach (var image in review.Images.ToList())
        {
            var entry = context.Entry(image);
            if (entry.State is EntityState.Added or EntityState.Deleted)
            {
                continue;
            }

            var isStored = await context.ReviewImages
                .AsNoTracking()
                .AnyAsync(stored => stored.Id == image.Id, cancellationToken);

            if (!isStored)
            {
                entry.State = EntityState.Added;
            }
        }

        review.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Review review, CancellationToken cancellationToken = default)
    {
        context.Reviews.Remove(review);
        await context.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<ReviewDto> ProjectToDto(IQueryable<Review> reviews)
    {
        return reviews.Select(review => new ReviewDto
        {
            Id = review.Id,
            KostId = review.KostId,
            KostName = review.Kost != null ? review.Kost.Name : string.Empty,
            KostOwnerId = review.Kost != null ? review.Kost.OwnerId : null,
            UserId = review.UserId,
            UserName = context.Users
                .Where(user => user.Id == review.UserId)
                .Select(user => user.FullName)
                .FirstOrDefault() ?? string.Empty,
            UserEmail = context.Users
                .Where(user => user.Id == review.UserId)
                .Select(user => user.Email)
                .FirstOrDefault() ?? string.Empty,
            Rating = review.Rating,
            CleanlinessRating = review.CleanlinessRating,
            SafetyRating = review.SafetyRating,
            Comment = review.Comment,
            Images = review.Images
                .OrderBy(image => image.Id)
                .Select(image => new ReviewImageDto
                {
                    Id = image.Id,
                    ImagePath = image.ImagePath,
                    ThumbnailPath = image.ThumbnailPath,
                    Caption = image.Caption
                })
                .ToList(),
            CreatedAt = review.CreatedAt,
            UpdatedAt = review.UpdatedAt
        });
    }

    private IQueryable<Review> ApplyFilters(
        IQueryable<Review> reviews,
        ReviewQueryDto query,
        Guid? ownerId)
    {
        reviews = ApplySearch(reviews, query.SearchTerm);

        if (query.KostId is not null)
        {
            reviews = reviews.Where(review => review.KostId == query.KostId);
        }

        if (ownerId is not null)
        {
            reviews = reviews.Where(review => review.Kost != null && review.Kost.OwnerId == ownerId);
        }

        if (query.Rating is not null)
        {
            reviews = reviews.Where(review => review.Rating == query.Rating);
        }

        if (query.MaxRating is not null)
        {
            reviews = reviews.Where(review => review.Rating <= query.MaxRating);
        }

        return reviews;
    }

    private IQueryable<Review> ApplySearch(IQueryable<Review> reviews, string? searchTerm)
    {
        var term = searchTerm?.Trim();
        if (string.IsNullOrEmpty(term))
        {
            return reviews;
        }

        var pattern = $"%{term.ToLower()}%";

        return reviews.Where(review =>
            EF.Functions.Like(review.Comment.ToLower(), pattern)
            || (review.Kost != null && EF.Functions.Like(review.Kost.Name.ToLower(), pattern))
            || context.Users.Any(user =>
                user.Id == review.UserId
                && (EF.Functions.Like(user.FullName.ToLower(), pattern)
                    || (user.Email != null && EF.Functions.Like(user.Email.ToLower(), pattern)))));
    }
}
