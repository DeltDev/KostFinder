using System.Text.Json;
using KostFinder.E2ETests.Models;
using Microsoft.Playwright;

namespace KostFinder.E2ETests.Utilities;

public static class AuthSeed
{
    /// <summary>
    /// Mirrors the UI's zustand-persisted auth state. The API now keeps the refresh
    /// token in an HttpOnly cookie, so only token/user/isAuthenticated are stored.
    /// </summary>
    public static Task SeedAsync(IBrowserContext context, TestUser user, string accessToken)
    {
        var state = JsonSerializer.Serialize(new
        {
            state = new
            {
                token = accessToken,
                user = new
                {
                    id = user.Id.ToString(),
                    email = user.Email,
                    fullName = user.FullName,
                    roles = new[] { user.Role.ToLowerInvariant() }
                },
                isAuthenticated = true
            },
            version = 2
        });

        return context.AddInitScriptAsync($$"""
            if (location.protocol.startsWith('http')) {
              try { localStorage.setItem('kostfinder_auth', {{JsonSerializer.Serialize(state)}}); } catch (e) {}
            }
            """);
    }
}
