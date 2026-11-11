using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Users;

public record UpdateUserRequestDto(
    string FullName = "",
    string Email = "",
    UserRole Role = UserRole.User
);
