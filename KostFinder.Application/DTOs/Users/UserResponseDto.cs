using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Users;

public class UserResponseDto
{
    public Guid Id { get; init; }
    public string Email { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public UserRole Role { get; init; }
    public DateTime CreatedAt { get; init; }
}

