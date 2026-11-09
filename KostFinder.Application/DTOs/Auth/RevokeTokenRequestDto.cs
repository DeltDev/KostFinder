namespace KostFinder.Application.DTOs.Auth;

public class RevokeTokenRequestDto
{
    public string RefreshToken { get; init; } = string.Empty;
}

