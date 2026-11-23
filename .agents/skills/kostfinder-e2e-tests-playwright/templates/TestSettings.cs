using Microsoft.Extensions.Configuration;

namespace KostFinder.E2ETests.Setup;

public sealed class TestSettings
{
    public string? BaseUrl { get; init; }
    public string? ApiBaseUrl { get; init; }
    public string? Environment { get; init; }

    public static TestSettings Load()
    {
        var environment =
            System.Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
            ?? "Development";

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        return configuration.GetSection("TestSettings").Get<TestSettings>()
            ?? new TestSettings();
    }

    public void Validate(bool requireApiUrl = false)
    {
        if (string.IsNullOrWhiteSpace(BaseUrl))
            throw new InvalidOperationException("TestSettings:BaseUrl is required.");

        if (requireApiUrl && string.IsNullOrWhiteSpace(ApiBaseUrl))
            throw new InvalidOperationException("TestSettings:ApiBaseUrl is required.");
    }
}
