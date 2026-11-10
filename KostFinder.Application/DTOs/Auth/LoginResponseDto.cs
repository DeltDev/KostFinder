namespace KostFinder.Application.DTOs.Auth;

public class LoginResponseDto
{
    public string AccessToken { get; init; } = string.Empty;
    public string RefreshToken { get; init; } = string.Empty;
    public int ExpiresIn { get; init; }
    public AuthUserDto User { get; init; } = null!;
}
