namespace KostFinder.Application.DTOs.Auth;

public record LoginResultDto(
    string AccessToken,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt,
    int ExpiresIn,
    AuthUserDto User
);
