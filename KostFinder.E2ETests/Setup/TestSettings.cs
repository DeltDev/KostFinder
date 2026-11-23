using System.Diagnostics.CodeAnalysis;
using DotNetEnv;
using Microsoft.Extensions.Configuration;

namespace KostFinder.E2ETests.Setup;

// The configuration binder needs public setters to apply appsettings and environment overrides.
[SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
public sealed class TestSettings
{
    public string BaseUrl { get; set; } = "http://localhost:3000";
    public string ApiBaseUrl { get; set; } = "http://localhost:5144";

    public static TestSettings Load()
    {
        var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";

        // Local dev only. CI/Docker set DOTNET_ENVIRONMENT=Testing and inject
        // real environment variables, which take precedence over any .env file.
        if (!string.Equals(environment, "Testing", StringComparison.OrdinalIgnoreCase))
        {
            var envFile = FindEnvFile();
            if (envFile is not null)
            {
                Env.Load(envFile);
            }
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var settings = new TestSettings();
        configuration.GetSection(nameof(TestSettings)).Bind(settings);
        return settings;
    }

    private static string? FindEnvFile()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, ".env");
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        return null;
    }
}
