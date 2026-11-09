using KostFinder.Application.Common.Result;
using KostFinder.Application.Configurations;
using KostFinder.Application.DTOs.Auth;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace KostFinder.Infrastructure.Services;

public class AuthService(
    UserManager<ApplicationUser> userManager,
    IJwtTokenService jwtTokenService,
    IOptions<JwtOptions> jwtOptions
) : IAuthService
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    public async Task<ServiceResult<LoginResponseDto>> LoginAsync(LoginRequestDto request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user == null)
            return ServiceResult<LoginResponseDto>.Failure("Invalid email or password.");

        var isPasswordValid = await userManager.CheckPasswordAsync(user, request.Password);
        if (!isPasswordValid)
            return ServiceResult<LoginResponseDto>.Failure("Invalid email or password.");

        var roles = await userManager.GetRolesAsync(user);
        var token = jwtTokenService.GenerateToken(
            user.Id,
            user.Email ?? string.Empty,
            user.FullName,
            roles
        );

        var response = new LoginResponseDto
        {
            AccessToken = token,
            ExpiresIn = (int)TimeSpan.FromMinutes(_jwtOptions.ExpiryInMinutes).TotalSeconds,
            User = new AuthUserDto
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                FullName = user.FullName,
                Roles = roles
            }
        };

        return ServiceResult<LoginResponseDto>.Success(
            response,
            "Login successful."
        );
    }

    public async Task<ServiceResult<AuthUserDto>> GetCurrentUserAsync(Guid userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            return ServiceResult<AuthUserDto>.Failure("User not found.");

        var roles = await userManager.GetRolesAsync(user);

        var authUser = new AuthUserDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            Roles = roles
        };

        return ServiceResult<AuthUserDto>.Success(authUser);
    }
}