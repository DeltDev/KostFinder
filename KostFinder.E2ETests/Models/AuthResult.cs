namespace KostFinder.E2ETests.Models;

// ReSharper disable NotAccessedPositionalProperty.Global
public sealed record AuthResult(
    string AccessToken,
    Guid UserId,
    string Email,
    string FullName,
    IReadOnlyList<string> Roles);
// ReSharper restore NotAccessedPositionalProperty.Global
