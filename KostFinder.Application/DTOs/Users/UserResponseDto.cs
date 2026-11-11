using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Users;

public record UserResponseDto(
    Guid Id = default,
    string Email = "",
    string FullName = "",
    string? PhoneNumber = null,
    UserRole Role = UserRole.User,
    DateTime CreatedAt = default,
    DateTime? UpdatedAt = null
);
