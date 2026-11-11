using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Users;

public record UpdateUserRequestDto(
    string FullName = "",
    string Email = "",
    string? PhoneNumber = null,
    UserRole Role = UserRole.User
);
