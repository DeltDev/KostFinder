using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Users;

public class CreateUserRequestDto
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public UserRole Role { get; init; }
}

