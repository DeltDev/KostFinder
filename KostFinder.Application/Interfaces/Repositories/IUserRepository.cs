using KostFinder.Application.Common.Models;
using KostFinder.Application.DTOs.Users;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<PagedResult<User>> GetAllAsync(
        UserFilterQueryDto query,
        CancellationToken cancellationToken = default
    );

    Task<UserSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);

    Task<int> CountCreatedSinceAsync(
        DateTime since,
        CancellationToken cancellationToken = default
    );

    Task<IReadOnlyList<User>> GetAllByRoleAsync(
        UserRole role,
        string? search = null,
        CancellationToken cancellationToken = default
    );

    Task<bool> ExistsByIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<bool> ExistsInRoleAsync(
        Guid userId,
        UserRole role,
        CancellationToken cancellationToken = default
    );

    Task<string?> GetFullNameByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    );

    Task<bool> ExistsByEmailAsync(
        string email,
        bool includeDeleted = false,
        CancellationToken cancellationToken = default
    );
}
