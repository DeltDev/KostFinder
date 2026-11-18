using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Auth;

namespace KostFinder.Application.Interfaces.Services;

public interface IAuthService
{
    Task<ServiceResult<LoginResponseDto>> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<RefreshTokenResponseDto>> RefreshTokenAsync(
        RefreshTokenRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<bool>> RevokeTokenAsync(
        RevokeTokenRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<AuthUserDto>> GetCurrentUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<AuthUserDto>> UpdateProfileAsync(
        Guid userId,
        UpdateProfileRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<bool>> ChangePasswordAsync(
        Guid userId,
        ChangePasswordRequestDto request,
        CancellationToken cancellationToken = default
    );
}
