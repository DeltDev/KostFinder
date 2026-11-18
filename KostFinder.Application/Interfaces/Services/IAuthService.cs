using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Auth;

namespace KostFinder.Application.Interfaces.Services;

public interface IAuthService
{
    Task<ServiceResult<LoginResponseDto>> LoginAsync(LoginRequestDto request);
    Task<ServiceResult<RefreshTokenResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request);
    Task<ServiceResult<bool>> RevokeTokenAsync(RevokeTokenRequestDto request);
    Task<ServiceResult<AuthUserDto>> GetCurrentUserAsync(Guid userId);
    Task<ServiceResult<AuthUserDto>> UpdateProfileAsync(Guid userId, UpdateProfileRequestDto request);
}
