# Project setup: .NET + Playwright + NUnit

Starter files: `templates/KostFinder.E2ETests.csproj`, `templates/BaseTest.cs`.

Create the project from the solution root:

```bash
dotnet new nunit -n KostFinder.E2ETests
dotnet add KostFinder.E2ETests package Microsoft.Playwright.NUnit
dotnet sln add KostFinder.E2ETests/KostFinder.E2ETests.csproj
dotnet build KostFinder.E2ETests
```

Keep it separate from `KostFinder.Tests`. Use package versions compatible with the solution's target framework and dependency policy.

After build, install browsers using the generated Playwright script:

```powershell
pwsh .\KostFinder.E2ETests\bin\Debug\net8.0\playwright.ps1 install
```

Linux CI:

```bash
pwsh ./KostFinder.E2ETests/bin/Debug/net8.0/playwright.ps1 install --with-deps chromium
```

The output path depends on the actual target framework and build configuration. Do not use `npx playwright install` as the default for a C# project.

`WebApplicationFactory` can be useful for ASP.NET Core integration testing, but it does not automatically launch a separate React/Vite frontend. For browser E2E, make the frontend, API, and test database available through a documented lifecycle strategy.
