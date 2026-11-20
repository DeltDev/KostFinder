namespace KostFinder.Application.DTOs.Auth;

public record AuthUserDto(
    Guid Id,
    string Email,
    string FullName,
    IList<string> Roles
);
