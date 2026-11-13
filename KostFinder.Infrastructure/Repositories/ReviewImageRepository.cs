using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Infrastructure.Repositories;

public class ReviewImageRepository(AppDbContext context) : IReviewImageRepository
{
    public Task<Review?> GetReviewAsync(Guid reviewId, CancellationToken cancellationToken = default) =>
        context.Reviews.FirstOrDefaultAsync(review => review.Id == reviewId, cancellationToken);

    public async Task AddAsync(ReviewImage image, CancellationToken cancellationToken = default)
    {
        await context.ReviewImages.AddAsync(image, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}
