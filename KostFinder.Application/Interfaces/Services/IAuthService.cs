using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Auth;

namespace KostFinder.Application.Interfaces.Services;

public interface IAuthService
{
    Task<ServiceResult<LoginResponseDto>> LoginAsync(LoginRequestDto request);
    Task<ServiceResult<AuthUserDto>> GetCurrentUserAsync(Guid userId);
}
