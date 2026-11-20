namespace KostFinder.Application.Configurations;

public class AuthCookieOptions
{
    public const string SectionName = "AuthCookie";

    public string Name { get; init; } = "kostfinder_refresh_token";
    public string Path { get; init; } = "/api/Auth";
    public string SameSite { get; init; } = "Lax";
    public bool Secure { get; init; } = true;
}
