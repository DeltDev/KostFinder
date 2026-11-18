using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Users;

namespace KostFinder.Application.Interfaces.Services;

public interface IUserService
{
    Task<ServiceResult<UserResponseDto>> CreateUserAsync(
        CreateUserRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<UserResponseDto>> UpdateUserAsync(
        Guid id,
        UpdateUserRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<UserResponseDto>> UpdateUserRoleAsync(
        Guid id,
        UpdateUserRoleRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<PagedResult<UserResponseDto>>> GetAllUsersAsync(
        UserFilterQueryDto query,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<IReadOnlyList<KostOwnerOptionDto>>> GetKostOwnersAsync(
        string? search = null,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<UserSummaryDto>> GetUserSummaryAsync(
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<bool>> DeleteUserAsync(
        Guid id,
        CancellationToken cancellationToken = default
    );
}