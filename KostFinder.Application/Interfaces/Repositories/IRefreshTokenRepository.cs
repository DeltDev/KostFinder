using KostFinder.Domain.Models;

namespace KostFinder.Application.Interfaces.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenAsync(
        string token,
        CancellationToken cancellationToken = default
    );

    Task AddAsync(
        RefreshToken refreshToken,
        CancellationToken cancellationToken = default
    );

    Task UpdateAsync(
        RefreshToken refreshToken,
        CancellationToken cancellationToken = default
    );

    Task RevokeAllByUserIdAsync(
        Guid userId,
        DateTime revokedAt,
        CancellationToken cancellationToken = default
    );
}
