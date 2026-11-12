using AutoMapper;
using FluentValidation;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Users;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;

namespace KostFinder.Infrastructure.Services;

public class UserService(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole<Guid>> roleManager,
    IValidator<CreateUserRequestDto> validator,
    IUserRepository userRepository,
    ICurrentUserService currentUserService,
    IRefreshTokenRepository refreshTokenRepository,
    IMapper mapper
) : IUserService
{
    public async Task<ServiceResult<PagedResult<UserResponseDto>>> GetAllUsersAsync(
        UserFilterQueryDto query,
        CancellationToken cancellationToken = default
    )
    {
        var pagedUsers = await userRepository.GetAllAsync(query, cancellationToken);
        var mappedItems = mapper.Map<IReadOnlyList<UserResponseDto>>(pagedUsers.Items);

        var response = new PagedResult<UserResponseDto>
        {
            Items = mappedItems,
            PageNumber = pagedUsers.PageNumber,
            PageSize = pagedUsers.PageSize,
            TotalCount = pagedUsers.TotalCount
        };

        return ServiceResult<PagedResult<UserResponseDto>>.Success(
            response,
            "Users retrieved successfully."
        );
    }

    public async Task<ServiceResult<UserSummaryDto>> GetUserSummaryAsync(
        CancellationToken cancellationToken = default
    )
    {
        var summary = await userRepository.GetSummaryAsync(cancellationToken);

        return ServiceResult<UserSummaryDto>.Success(
            summary,
            "User summary retrieved successfully."
        );
    }

    public async Task<ServiceResult<UserResponseDto>> CreateUserAsync(
        CreateUserRequestDto request,
        CancellationToken cancellationToken = default
    )
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();

            return ServiceResult<UserResponseDto>.Failure(
                errors,
                "Validation failed.",
                ServiceErrorType.Validation
            );
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var existingUser = await userManager.FindByEmailAsync(normalizedEmail);
        if (existingUser != null || await userRepository.ExistsByEmailAsync(normalizedEmail, true, cancellationToken))
            return ServiceResult<UserResponseDto>.Failure(
                "A user with this email already exists.",
                ServiceErrorType.Conflict
            );

        var roleName = request.Role.ToString();
        var roleExists = await roleManager.RoleExistsAsync(roleName);
        if (!roleExists)
            return ServiceResult<UserResponseDto>.Failure(
                $"Role '{roleName}' does not exist.",
                ServiceErrorType.Validation
            );

        var newUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = normalizedEmail,
            Email = normalizedEmail,
            FullName = request.FullName.Trim(),
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };

        var createResult = await userManager.CreateAsync(newUser, request.Password);
        if (!createResult.Succeeded)
        {
            var errors = createResult.Errors.Select(e => e.Description).ToList();

            return ServiceResult<UserResponseDto>.Failure(
                errors,
                "Failed to create user.",
                ServiceErrorType.Validation
            );
        }

        var roleResult = await userManager.AddToRoleAsync(newUser, roleName);
        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(newUser);
            var errors = roleResult.Errors.Select(e => e.Description).ToList();

            return ServiceResult<UserResponseDto>.Failure(
                errors,
                "Failed to assign role to user.",
                ServiceErrorType.Validation
            );
        }

        var response = new UserResponseDto
        {
            Id = newUser.Id,
            Email = newUser.Email,
            FullName = newUser.FullName,
            Role = request.Role,
            CreatedAt = newUser.CreatedAt
        };

        return ServiceResult<UserResponseDto>.Success(
            response,
            "User created successfully."
        );
    }

    public async Task<ServiceResult<bool>> DeleteUserAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        if (id == Guid.Empty)
            return ServiceResult<bool>.Failure(
                "User ID is required.",
                ServiceErrorType.Validation
            );

        if (!currentUserService.IsAuthenticated || currentUserService.UserId is null)
            return ServiceResult<bool>.Failure(
                "Authentication is required to delete a user.",
                ServiceErrorType.Unauthorized
            );

        if (currentUserService.UserId.Value == id)
            return ServiceResult<bool>.Failure(
                "You cannot delete your own account.",
                ServiceErrorType.Validation
            );

        var user = await userManager.FindByIdAsync(id.ToString());
        if (user is null || user.IsDeleted)
            return ServiceResult<bool>.Failure(
                $"User '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        var now = DateTime.UtcNow;
        user.IsDeleted = true;
        user.DeletedAt = now;
        user.UpdatedAt = now;
        user.SecurityStamp = Guid.NewGuid().ToString();

        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            var errors = updateResult.Errors.Select(e => e.Description).ToList();

            return ServiceResult<bool>.Failure(
                errors,
                "Failed to delete user.",
                ServiceErrorType.Validation
            );
        }

        await refreshTokenRepository.RevokeAllByUserIdAsync(user.Id, now, cancellationToken);

        return ServiceResult<bool>.Success(true, "User deleted successfully.");
    }
}