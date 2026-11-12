namespace KostFinder.Application.DTOs.Users;

public record UpdateUserRequestDto(
    string FullName = "",
    string Email = ""
);
