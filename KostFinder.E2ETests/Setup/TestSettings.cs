using Microsoft.Extensions.Configuration;

namespace KostFinder.E2ETests.Setup;

public sealed class TestSettings
{
    public string Environment { get; set; } = "Development";
    public string BaseUrl { get; set; } = "http://localhost:3000";
    public string ApiBaseUrl { get; set; } = "http://localhost:5144";

    public static TestSettings Load()
    {
        var environment = System.Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";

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
}
