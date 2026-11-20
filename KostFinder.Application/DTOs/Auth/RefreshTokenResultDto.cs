namespace KostFinder.Application.DTOs.Auth;

public record RefreshTokenResultDto(
    string AccessToken,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt,
    int ExpiresIn
);
