using FluentValidation;
using KostFinder.Application.Common.Result;
using KostFinder.Application.Configurations;
using KostFinder.Application.DTOs.Auth;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace KostFinder.Infrastructure.Services;

public class AuthService(
    UserManager<ApplicationUser> userManager,
    IJwtTokenService jwtTokenService,
    IOptions<JwtOptions> jwtOptions,
    IRefreshTokenRepository refreshTokenRepository,
    IValidator<UpdateProfileRequestDto> updateProfileValidator,
    IValidator<ChangePasswordRequestDto> changePasswordValidator
) : IAuthService
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    public async Task<ServiceResult<LoginResponseDto>> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken = default
    )
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user == null || user.IsDeleted)
            return ServiceResult<LoginResponseDto>.Failure("Invalid email or password.", ServiceErrorType.Unauthorized);

        var isPasswordValid = await userManager.CheckPasswordAsync(user, request.Password);
        if (!isPasswordValid)
            return ServiceResult<LoginResponseDto>.Failure("Invalid email or password.", ServiceErrorType.Unauthorized);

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

        await refreshTokenRepository.AddAsync(refreshToken, cancellationToken);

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

    public async Task<ServiceResult<RefreshTokenResponseDto>> RefreshTokenAsync(
        RefreshTokenRequestDto request,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return ServiceResult<RefreshTokenResponseDto>.Failure("Refresh token is required.",
                ServiceErrorType.Validation);

        var existingToken = await refreshTokenRepository.GetByTokenAsync(
            request.RefreshToken,
            cancellationToken
        );

        if (existingToken is not { IsActive: true })
            return ServiceResult<RefreshTokenResponseDto>.Failure("Invalid or expired refresh token.",
                ServiceErrorType.Unauthorized);

        var user = await userManager.FindByIdAsync(existingToken.UserId.ToString());
        if (user == null || user.IsDeleted)
            return ServiceResult<RefreshTokenResponseDto>.Failure("User not found.", ServiceErrorType.NotFound);

        var newRefreshTokenString = jwtTokenService.GenerateRefreshToken();

        existingToken.Token = newRefreshTokenString;
        existingToken.ExpiresAt = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenExpiryInDays);
        existingToken.CreatedAt = DateTime.UtcNow;
        await refreshTokenRepository.UpdateAsync(existingToken, cancellationToken);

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

    public async Task<ServiceResult<bool>> RevokeTokenAsync(
        RevokeTokenRequestDto request,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return ServiceResult<bool>.Failure("Refresh token is required.", ServiceErrorType.Validation);

        var existingToken = await refreshTokenRepository.GetByTokenAsync(
            request.RefreshToken,
            cancellationToken
        );

        if (existingToken == null)
            return ServiceResult<bool>.Failure("Refresh token not found.", ServiceErrorType.NotFound);

        if (existingToken.IsRevoked)
            return ServiceResult<bool>.Failure("Refresh token is already revoked.", ServiceErrorType.Conflict);

        existingToken.RevokedAt = DateTime.UtcNow;
        await refreshTokenRepository.UpdateAsync(existingToken, cancellationToken);

        return ServiceResult<bool>.Success(true, "Token revoked successfully.");
    }

    public async Task<ServiceResult<AuthUserDto>> UpdateProfileAsync(
        Guid userId,
        UpdateProfileRequestDto request,
        CancellationToken cancellationToken = default
    )
    {
        var validationResult = await updateProfileValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return ServiceResult<AuthUserDto>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                errors
            );
        }

        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user == null || user.IsDeleted)
            return ServiceResult<AuthUserDto>.Failure("User not found.", ServiceErrorType.NotFound);

        user.FullName = request.FullName.Trim();
        user.UpdatedAt = DateTime.UtcNow;

        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            var errors = updateResult.Errors.Select(e => e.Description).ToList();
            return ServiceResult<AuthUserDto>.Failure(
                "Failed to update profile.",
                ServiceErrorType.Validation,
                errors
            );
        }

        var roles = await userManager.GetRolesAsync(user);

        var authUser = new AuthUserDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            Roles = roles
        };

        return ServiceResult<AuthUserDto>.Success(
            authUser,
            "Profile updated successfully."
        );
    }

    public async Task<ServiceResult<bool>> ChangePasswordAsync(
        Guid userId,
        ChangePasswordRequestDto request,
        CancellationToken cancellationToken = default
    )
    {
        var validationResult = await changePasswordValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return ServiceResult<bool>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                errors
            );
        }

        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user == null || user.IsDeleted)
            return ServiceResult<bool>.Failure("User not found.", ServiceErrorType.NotFound);

        var changeResult = await userManager.ChangePasswordAsync(
            user,
            request.CurrentPassword,
            request.NewPassword
        );

        if (!changeResult.Succeeded)
        {
            var errors = changeResult.Errors.Select(e => e.Description).ToList();
            return ServiceResult<bool>.Failure(
                "Failed to change password.",
                ServiceErrorType.Validation,
                errors
            );
        }

        await refreshTokenRepository.RevokeAllByUserIdAsync(
            user.Id,
            DateTime.UtcNow,
            cancellationToken
        );

        return ServiceResult<bool>.Success(true, "Password changed successfully.");
    }

    public async Task<ServiceResult<AuthUserDto>> GetCurrentUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    )
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user == null || user.IsDeleted)
            return ServiceResult<AuthUserDto>.Failure("User not found.", ServiceErrorType.NotFound);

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