using System.Text.Json;
using KostFinder.E2ETests.Models;
using Microsoft.Playwright;

namespace KostFinder.E2ETests.Utilities;

public static class AuthSeed
{
    public static Task SeedAsync(
        IBrowserContext context,
        TestUser user,
        string accessToken,
        string refreshToken)
    {
        var state = JsonSerializer.Serialize(new
        {
            state = new
            {
                token = accessToken,
                refreshToken = refreshToken,
                user = new
                {
                    id = user.Id.ToString(),
                    email = user.Email,
                    fullName = user.FullName,
                    roles = new[] { user.Role.ToLowerInvariant() }
                },
                isAuthenticated = true
            },
            version = 0
        });

        return context.AddInitScriptAsync($$"""
            if (location.protocol.startsWith('http')) {
              try { localStorage.setItem('kostfinder_auth', {{JsonSerializer.Serialize(state)}}); } catch (e) {}
            }
            """);
    }
}
