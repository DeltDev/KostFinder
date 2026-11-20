namespace KostFinder.E2ETests.Models;

public sealed record AuthResult(
    string AccessToken,
    string RefreshToken,
    Guid UserId,
    string Email,
    string FullName,
    IReadOnlyList<string> Roles);
