using System.Text.Json;
using Microsoft.Playwright;

namespace KostFinder.E2ETests.Utilities;

public static class LocaleSeed
{
    public static Task SeedAsync(IBrowserContext context, string locale = "id")
    {
        var state = JsonSerializer.Serialize(new { state = new { locale }, version = 0 });

        return context.AddInitScriptAsync($$"""
            if (location.protocol.startsWith('http')) {
              try { localStorage.setItem('kostfinder-locale', {{JsonSerializer.Serialize(state)}}); } catch (e) {}
            }
            """);
    }
}
