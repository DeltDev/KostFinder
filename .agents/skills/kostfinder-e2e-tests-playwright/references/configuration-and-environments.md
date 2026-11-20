# Configuration and environments

Starter files: `templates/appsettings*.json`, `templates/KostFinder.E2ETests.runsettings`, `templates/TestSettings.cs`, `templates/BrowserConfiguration.cs`, `templates/.env.example`.

## Responsibilities

| File/source | Responsibility |
|---|---|
| `KostFinder.E2ETests.runsettings` | Playwright NUnit browser/run options and test-run environment variables |
| `appsettings.json` | Shared non-secret application/test defaults |
| `appsettings.Development.json` | Local development values |
| `appsettings.Testing.json` | Non-secret testing defaults |
| Environment variables | Deployment URLs, CI overrides, and secrets |
| `.env.example` | Documentation of local environment variable names; not loaded automatically |

Do not define the same browser option in both `.runsettings` and a separate C# configuration model unless there is a concrete reason. The Playwright .NET NUnit runner can read browser options directly from `.runsettings`.

## Example appsettings

`appsettings.json`:

```json
{
  "TestSettings": {
    "Environment": "Development"
  }
}
```

`appsettings.Development.json`:

```json
{
  "TestSettings": {
    "BaseUrl": "http://localhost:3000",
    "ApiBaseUrl": "http://localhost:5144"
  }
}
```

`appsettings.Testing.json`:

```json
{
  "TestSettings": {
    "Environment": "Testing"
  }
}
```

Prefer environment variables for deployed URLs:

- `TestSettings__BaseUrl`
- `TestSettings__ApiBaseUrl`

The double underscore maps to a configuration section separator in .NET environment-variable configuration.

## Configuration loader

Install/use `Microsoft.Extensions.Configuration.Json`, `Microsoft.Extensions.Configuration.Binder`, and `Microsoft.Extensions.Configuration.EnvironmentVariables` when not already available through the project dependency graph.

```csharp
using Microsoft.Extensions.Configuration;

var environment =
    Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
    ?? "Development";

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .AddJsonFile($"appsettings.{environment}.json", optional: true)
    .AddEnvironmentVariables()
    .Build();
```

Environment variables are added last so they override JSON values. The starter `templates/TestSettings.cs` wraps this in a `TestSettings.Load()` factory, and `templates/LoginTests.cs` consumes it.

Make sure JSON files are copied to the test output directory in the project file:

```xml
<ItemGroup>
  <None Update="appsettings*.json" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

## `.env` caution

.NET does not load `.env` files automatically. `.env.example` documents names and expected values. For local use, export variables in the shell or configure them in the IDE. Only add a dotenv package if the team explicitly wants that behavior.

## Local versus CI browser options

A local runsettings file can use headed mode and SlowMo:

```xml
<RunSettings>
  <Playwright>
    <BrowserName>chromium</BrowserName>
    <ExpectTimeout>5000</ExpectTimeout>
    <LaunchOptions>
      <Headless>false</Headless>
      <SlowMo>300</SlowMo>
    </LaunchOptions>
  </Playwright>
  <RunConfiguration>
    <EnvironmentVariables>
      <DOTNET_ENVIRONMENT>Development</DOTNET_ENVIRONMENT>
    </EnvironmentVariables>
  </RunConfiguration>
</RunSettings>
```

CI can override these settings via the test runner command line:

```bash
dotnet test --settings KostFinder.E2ETests/KostFinder.E2ETests.runsettings -- Playwright.LaunchOptions.Headless=true Playwright.LaunchOptions.SlowMo=0
```

Alternatively, maintain separate local and CI `.runsettings` files if the team prefers explicit files. The screenshot/trace-on-failure policy must be implemented/configured using the capabilities supported by the chosen test runner/package version; do not assume an arbitrary XML key is supported.
