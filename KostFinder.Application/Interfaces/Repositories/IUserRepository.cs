using KostFinder.Application.DTOs.Users;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<UserSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);
}

