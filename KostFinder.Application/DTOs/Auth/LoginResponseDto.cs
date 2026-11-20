namespace KostFinder.Application.DTOs.Auth;

public record LoginResponseDto(
    string AccessToken,
    int ExpiresIn,
    AuthUserDto User
);
