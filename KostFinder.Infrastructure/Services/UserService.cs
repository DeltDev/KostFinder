using AutoMapper;
using FluentValidation;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.Common.Transactions;
using KostFinder.Application.DTOs.Users;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using KostFinder.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;

namespace KostFinder.Infrastructure.Services;

public class UserService(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole<Guid>> roleManager,
    IValidator<CreateUserRequestDto> validator,
    IValidator<UpdateUserRequestDto> updateValidator,
    IValidator<UpdateUserRoleRequestDto> updateRoleValidator,
    ICurrentUserService currentUserService,
    IUserRepository userRepository,
    IRefreshTokenRepository refreshTokenRepository,
    ITransactionManager transactionManager,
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

    public async Task<ServiceResult<IReadOnlyList<KostOwnerOptionDto>>> GetKostOwnersAsync(
        string? search = null,
        CancellationToken cancellationToken = default
    )
    {
        var owners = await userRepository.GetAllByRoleAsync(
            UserRole.KostOwner,
            search,
            cancellationToken
        );

        var response = owners
            .Select(owner => new KostOwnerOptionDto(owner.Id, owner.FullName, owner.Email))
            .ToList();

        return ServiceResult<IReadOnlyList<KostOwnerOptionDto>>.Success(
            response,
            "Kost owners retrieved successfully."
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
                "Validation failed.",
                ServiceErrorType.Validation,
                errors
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

        await using var transaction = await transactionManager.BeginAsync(cancellationToken);

        var createResult = await userManager.CreateAsync(newUser, request.Password);
        if (!createResult.Succeeded)
        {
            var errors = createResult.Errors.Select(e => e.Description).ToList();

            return ServiceResult<UserResponseDto>.Failure(
                "Failed to create user.",
                ServiceErrorType.Validation,
                errors
            );
        }

        var roleResult = await userManager.AddToRoleAsync(newUser, roleName);
        if (!roleResult.Succeeded)
        {
            var errors = roleResult.Errors.Select(e => e.Description).ToList();

            return ServiceResult<UserResponseDto>.Failure(
                "Failed to assign role to user.",
                ServiceErrorType.Validation,
                errors
            );
        }

        await transaction.CommitAsync(cancellationToken);

        var response = new UserResponseDto
        {
            Id = newUser.Id,
            Email = newUser.Email,
            FullName = newUser.FullName,
            Role = request.Role,
            CreatedAt = newUser.CreatedAt,
            UpdatedAt = newUser.UpdatedAt
        };

        return ServiceResult<UserResponseDto>.Success(
            response,
            "User created successfully."
        );
    }

    public async Task<ServiceResult<UserResponseDto>> UpdateUserAsync(
        Guid id,
        UpdateUserRequestDto request,
        CancellationToken cancellationToken = default
    )
    {
        var validationResult = await updateValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return ServiceResult<UserResponseDto>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                errors
            );
        }

        var user = await userManager.FindByIdAsync(id.ToString());
        if (user == null || user.IsDeleted)
            return ServiceResult<UserResponseDto>.Failure(
                $"User with ID '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        if (!string.Equals(user.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase))
        {
            var existingUserWithEmail = await userManager.FindByEmailAsync(normalizedEmail);
            if ((existingUserWithEmail != null && existingUserWithEmail.Id != id) ||
                await userRepository.ExistsByEmailAsync(normalizedEmail, true, cancellationToken))
                return ServiceResult<UserResponseDto>.Failure(
                    "A user with this email already exists.",
                    ServiceErrorType.Conflict
                );
        }

        user.Email = normalizedEmail;
        user.UserName = normalizedEmail;
        user.FullName = request.FullName.Trim();
        user.UpdatedAt = DateTime.UtcNow;

        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            var errors = updateResult.Errors.Select(e => e.Description).ToList();
            return ServiceResult<UserResponseDto>.Failure(
                "Failed to update user.",
                ServiceErrorType.Validation,
                errors
            );
        }

        var existingRoles = await userManager.GetRolesAsync(user);
        var role = Enum.TryParse<UserRole>(existingRoles.FirstOrDefault(), true, out var parsedRole)
            ? parsedRole
            : UserRole.User;

        var response = new UserResponseDto
        {
            Id = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            Role = role,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };

        return ServiceResult<UserResponseDto>.Success(
            response,
            "User updated successfully."
        );
    }

    public async Task<ServiceResult<UserResponseDto>> UpdateUserRoleAsync(
        Guid id,
        UpdateUserRoleRequestDto request,
        CancellationToken cancellationToken = default
    )
    {
        var validationResult = await updateRoleValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return ServiceResult<UserResponseDto>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                errors
            );
        }

        var user = await userManager.FindByIdAsync(id.ToString());
        if (user == null || user.IsDeleted)
            return ServiceResult<UserResponseDto>.Failure(
                $"User with ID '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        var roleName = request.Role.ToString();
        var roleExists = await roleManager.RoleExistsAsync(roleName);
        if (!roleExists)
            return ServiceResult<UserResponseDto>.Failure(
                $"Role '{roleName}' does not exist.",
                ServiceErrorType.Validation
            );

        var existingRoles = await userManager.GetRolesAsync(user);

        // Self-demotion guard: Admin cannot demote their own account from the Admin role
        if (currentUserService.UserId.HasValue &&
            currentUserService.UserId.Value == id &&
            existingRoles.Contains(nameof(UserRole.Admin), StringComparer.OrdinalIgnoreCase) &&
            request.Role != UserRole.Admin
           )
            return ServiceResult<UserResponseDto>.Failure(
                "Administrator cannot demote their own account from the Admin role.",
                ServiceErrorType.Forbidden
            );

        var hasExactTargetRole = existingRoles.Count == 1 &&
                                 string.Equals(existingRoles[0], roleName, StringComparison.OrdinalIgnoreCase);

        await using var transaction = await transactionManager.BeginAsync(cancellationToken);

        if (!hasExactTargetRole)
        {
            if (existingRoles.Count > 0)
            {
                var removeResult = await userManager.RemoveFromRolesAsync(user, existingRoles);
                if (!removeResult.Succeeded)
                {
                    var errors = removeResult.Errors.Select(e => e.Description).ToList();
                    return ServiceResult<UserResponseDto>.Failure(
                        "Failed to update user roles.",
                        ServiceErrorType.Validation,
                        errors
                    );
                }
            }

            var addResult = await userManager.AddToRoleAsync(user, roleName);
            if (!addResult.Succeeded)
            {
                var errors = addResult.Errors.Select(e => e.Description).ToList();
                return ServiceResult<UserResponseDto>.Failure(
                    "Failed to assign new role to user.",
                    ServiceErrorType.Validation,
                    errors
                );
            }

            user.UpdatedAt = DateTime.UtcNow;
            var updateResult = await userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                var errors = updateResult.Errors.Select(e => e.Description).ToList();
                return ServiceResult<UserResponseDto>.Failure(
                    "Failed to update user.",
                    ServiceErrorType.Validation,
                    errors
                );
            }
        }

        await transaction.CommitAsync(cancellationToken);

        var response = new UserResponseDto(
            user.Id,
            user.Email ?? string.Empty,
            user.FullName,
            request.Role,
            user.CreatedAt,
            user.UpdatedAt
        );

        return ServiceResult<UserResponseDto>.Success(
            response,
            "User role updated successfully."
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

        await using var transaction = await transactionManager.BeginAsync(cancellationToken);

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
                "Failed to delete user.",
                ServiceErrorType.Validation,
                errors
            );
        }

        await refreshTokenRepository.RevokeAllByUserIdAsync(user.Id, now, cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return ServiceResult<bool>.Success(true, "User deleted successfully.");
    }
}