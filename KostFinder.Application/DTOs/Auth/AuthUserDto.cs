namespace KostFinder.Application.DTOs.Auth;

public class AuthUserDto
{
    public Guid Id { get; init; }
    public string Email { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public IList<string> Roles { get; init; } = new List<string>();
}