using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Infrastructure.Repositories;

public class RefreshTokenRepository(AppDbContext context) : IRefreshTokenRepository
{
    public async Task<RefreshToken?> GetByTokenAsync(string token)
    {
        return await context.RefreshTokens.FirstOrDefaultAsync(
            rt => rt.Token == token
        );
    }

    public async Task AddAsync(RefreshToken refreshToken)
    {
        await context.RefreshTokens.AddAsync(refreshToken);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(RefreshToken refreshToken)
    {
        context.RefreshTokens.Update(refreshToken);
        await context.SaveChangesAsync();
    }

    public async Task RevokeAllByUserIdAsync(
        Guid userId,
        DateTime revokedAt,
        CancellationToken cancellationToken = default
    )
    {
        var activeTokens = await context.RefreshTokens
            .Where(rt => rt.UserId == userId && rt.RevokedAt == null)
            .ToListAsync(cancellationToken);

        if (activeTokens.Count == 0)
            return;

        foreach (var token in activeTokens)
            token.RevokedAt = revokedAt;

        await context.SaveChangesAsync(cancellationToken);
    }
}