namespace KostFinder.E2ETests.Models;

public sealed record AuthResult(
    string AccessToken,
    Guid UserId,
    string Email,
    string FullName,
    IReadOnlyList<string> Roles);
