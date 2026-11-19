using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Dashboard;

/// <summary>
///     A recently registered account shown in the Administrator dashboard's user list.
/// </summary>
public record AdminDashboardRecentUserDto(
    Guid Id = default,
    string FullName = "",
    string Email = "",
    UserRole Role = UserRole.User,
    DateTime CreatedAt = default
);
