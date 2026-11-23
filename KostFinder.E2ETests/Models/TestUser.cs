namespace KostFinder.E2ETests.Models;

public sealed record TestUser(
// ReSharper disable NotAccessedPositionalProperty.Global
    string Key,
    string Email,
    string Password,
    string Role,
    string FullName = "",
    Guid Id = default)
// ReSharper restore NotAccessedPositionalProperty.Global
{
    public static TestUser FromEnvironment(string key, string role)
    {
        var prefix = $"E2E_{key.ToUpperInvariant()}_";
        var email = Environment.GetEnvironmentVariable(prefix + "EMAIL");
        var password = Environment.GetEnvironmentVariable(prefix + "PASSWORD");

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                $"Set {prefix}EMAIL and {prefix}PASSWORD before running authenticated tests. " +
                "See .env.example and the dev seed data in KostFinder.Infrastructure/Persistence/Seeders/IdentityDataSeeder.cs.");
        }

        return new TestUser(key, email, password, role);
    }
}
