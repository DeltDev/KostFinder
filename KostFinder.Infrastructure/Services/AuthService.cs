using KostFinder.Application.Common.Result;
using KostFinder.Application.Configurations;
using KostFinder.Application.DTOs.Auth;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Models;
using KostFinder.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace KostFinder.Infrastructure.Services;

public class AuthService(
    UserManager<ApplicationUser> userManager,
    IJwtTokenService jwtTokenService,
    IOptions<JwtOptions> jwtOptions,
    AppDbContext context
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
        var accessToken = jwtTokenService.GenerateToken(
            user.Id,
            user.Email ?? string.Empty,
            user.FullName,
            roles
        );

        var refreshTokenString = jwtTokenService.GenerateRefreshToken();
        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = refreshTokenString,
            ExpiresAt = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenExpiryInDays),
            CreatedAt = DateTime.UtcNow
        };

        context.RefreshTokens.Add(refreshToken);
        await context.SaveChangesAsync();

        var response = new LoginResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshTokenString,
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

    public async Task<ServiceResult<RefreshTokenResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return ServiceResult<RefreshTokenResponseDto>.Failure("Refresh token is required.");

        var existingToken = await context.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken);

        if (existingToken is not { IsActive: true })
            return ServiceResult<RefreshTokenResponseDto>.Failure("Invalid or expired refresh token.");

        var user = await userManager.FindByIdAsync(existingToken.UserId.ToString());
        if (user == null)
            return ServiceResult<RefreshTokenResponseDto>.Failure("User not found.");

        var newRefreshTokenString = jwtTokenService.GenerateRefreshToken();

        existingToken.RevokedAt = DateTime.UtcNow;
        existingToken.ReplacedByToken = newRefreshTokenString;

        var newRefreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = newRefreshTokenString,
            ExpiresAt = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenExpiryInDays),
            CreatedAt = DateTime.UtcNow
        };

        context.RefreshTokens.Add(newRefreshToken);
        await context.SaveChangesAsync();

        var roles = await userManager.GetRolesAsync(user);
        var accessToken = jwtTokenService.GenerateToken(
            user.Id,
            user.Email ?? string.Empty,
            user.FullName,
            roles
        );

        var response = new RefreshTokenResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshTokenString,
            ExpiresIn = (int)TimeSpan.FromMinutes(_jwtOptions.ExpiryInMinutes).TotalSeconds
        };

        return ServiceResult<RefreshTokenResponseDto>.Success(
            response,
            "Token refreshed successfully."
        );
    }

    public async Task<ServiceResult<bool>> RevokeTokenAsync(RevokeTokenRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return ServiceResult<bool>.Failure("Refresh token is required.");

        var existingToken = await context.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken);

        if (existingToken == null)
            return ServiceResult<bool>.Failure("Refresh token not found.");

        if (existingToken.IsRevoked)
            return ServiceResult<bool>.Failure("Refresh token is already revoked.");

        existingToken.RevokedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();

        return ServiceResult<bool>.Success(true, "Token revoked successfully.");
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