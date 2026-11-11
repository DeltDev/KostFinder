using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Users;

namespace KostFinder.Application.Interfaces.Services;

public interface IUserService
{
    Task<ServiceResult<UserResponseDto>> CreateUserAsync(
        CreateUserRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<IReadOnlyList<UserResponseDto>>> GetAllUsersAsync(
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<UserSummaryDto>> GetUserSummaryAsync(
        CancellationToken cancellationToken = default
    );
}