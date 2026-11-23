using FluentValidation;
using KostFinder.Application.Common.Result;
using KostFinder.Application.Common.Transactions;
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
    ITransactionManager transactionManager,
    IValidator<UpdateProfileRequestDto> updateProfileValidator,
    IValidator<ChangePasswordRequestDto> changePasswordValidator
) : IAuthService
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    public async Task<ServiceResult<LoginResultDto>> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken = default
    )
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user == null || user.IsDeleted)
            return ServiceResult<LoginResultDto>.Failure("Invalid email or password.", ServiceErrorType.Unauthorized);

        var isPasswordValid = await userManager.CheckPasswordAsync(user, request.Password);
        if (!isPasswordValid)
            return ServiceResult<LoginResultDto>.Failure("Invalid email or password.", ServiceErrorType.Unauthorized);

        var roles = await userManager.GetRolesAsync(user);
        var accessToken = jwtTokenService.GenerateToken(
            user.Id,
            user.Email ?? string.Empty,
            user.FullName,
            roles
        );

        var refreshTokenString = jwtTokenService.GenerateRefreshToken();
        var refreshTokenExpiresAt = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenExpiryInDays);
        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = refreshTokenString,
            ExpiresAt = refreshTokenExpiresAt,
            CreatedAt = DateTime.UtcNow
        };

        await refreshTokenRepository.AddAsync(refreshToken, cancellationToken);

        var expiresIn = (int)TimeSpan.FromMinutes(_jwtOptions.ExpiryInMinutes).TotalSeconds;
        var response = new LoginResultDto(
            accessToken,
            refreshTokenString,
            refreshTokenExpiresAt,
            expiresIn,
            new AuthUserDto(
                user.Id,
                user.Email ?? string.Empty,
                user.FullName,
                roles
            )
        );

        return ServiceResult<LoginResultDto>.Success(
            response,
            "Login successful."
        );
    }

    public async Task<ServiceResult<RefreshTokenResultDto>> RefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return ServiceResult<RefreshTokenResultDto>.Failure("Refresh token is required.",
                ServiceErrorType.Validation);

        var existingToken = await refreshTokenRepository.GetByTokenAsync(
            refreshToken,
            cancellationToken
        );

        if (existingToken is not { IsActive: true })
            return ServiceResult<RefreshTokenResultDto>.Failure("Invalid or expired refresh token.",
                ServiceErrorType.Unauthorized);

        var user = await userManager.FindByIdAsync(existingToken.UserId.ToString());
        if (user == null || user.IsDeleted)
            return ServiceResult<RefreshTokenResultDto>.Failure("User not found.", ServiceErrorType.NotFound);

        var newRefreshTokenString = jwtTokenService.GenerateRefreshToken();
        var newRefreshTokenExpiresAt = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenExpiryInDays);

        existingToken.Token = newRefreshTokenString;
        existingToken.ExpiresAt = newRefreshTokenExpiresAt;
        existingToken.CreatedAt = DateTime.UtcNow;
        await refreshTokenRepository.UpdateAsync(existingToken, cancellationToken);

        var roles = await userManager.GetRolesAsync(user);
        var accessToken = jwtTokenService.GenerateToken(
            user.Id,
            user.Email ?? string.Empty,
            user.FullName,
            roles
        );

        var response = new RefreshTokenResultDto(
            accessToken,
            newRefreshTokenString,
            newRefreshTokenExpiresAt,
            (int)TimeSpan.FromMinutes(_jwtOptions.ExpiryInMinutes).TotalSeconds
        );

        return ServiceResult<RefreshTokenResultDto>.Success(
            response,
            "Token refreshed successfully."
        );
    }

    public async Task<ServiceResult<bool>> RevokeTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return ServiceResult<bool>.Failure("Refresh token is required.", ServiceErrorType.Validation);

        var existingToken = await refreshTokenRepository.GetByTokenAsync(
            refreshToken,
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

        var authUser = new AuthUserDto(
            user.Id,
            user.Email ?? string.Empty,
            user.FullName,
            roles
        );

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

        await using var transaction = await transactionManager.BeginAsync(cancellationToken);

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

        await transaction.CommitAsync(cancellationToken);

        return ServiceResult<bool>.Success(true, "Password changed successfully.");
    }
}