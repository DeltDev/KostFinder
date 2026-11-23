namespace KostFinder.Application.DTOs.Auth;

public record RefreshTokenResponseDto(
    string AccessToken,
    int ExpiresIn
);
