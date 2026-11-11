using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Users;

namespace KostFinder.Application.Interfaces.Services;

public interface IUserService
{
    Task<ServiceResult<UserResponseDto>> CreateUserAsync(
        CreateUserRequestDto request,
        CancellationToken cancellationToken = default
    );
}