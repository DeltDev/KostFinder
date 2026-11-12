using KostFinder.Domain.Models;

namespace KostFinder.Application.Interfaces.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenAsync(string token);
    Task AddAsync(RefreshToken refreshToken);
    Task UpdateAsync(RefreshToken refreshToken);

    Task RevokeAllByUserIdAsync(
        Guid userId,
        DateTime revokedAt,
        CancellationToken cancellationToken = default
    );
}
