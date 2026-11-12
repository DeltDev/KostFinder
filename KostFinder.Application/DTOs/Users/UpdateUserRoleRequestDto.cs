using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Users;

public record UpdateUserRoleRequestDto(
    UserRole Role = default
);

