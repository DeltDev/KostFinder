# KostFinder.E2ETests

Browser end-to-end tests for KostFinder (NUnit + `Microsoft.Playwright.NUnit`, Chromium).

## Prerequisites

- .NET 8 SDK
- Node.js + npm
- Playwright Chromium binary (install once per Playwright version)

## Setup

```powershell
# from repository root
dotnet build KostFinder.E2ETests/KostFinder.E2ETests.csproj
pwsh .\KostFinder.E2ETests\bin\Debug\net8.0\playwright.ps1 install chromium
```

The browser talks to the **frontend** on `http://localhost:3000`; the API base
`http://localhost:5144` is used only for test-data arrangement and side-effect checks.

Start the application before running tests:

```powershell
$env:ConnectionStrings__DefaultConnection = "Data Source=kostfinder.e2e.db"
$env:FileStorage__RootPath = "Storage/Images/E2E"
dotnet run --project KostFinder.API --launch-profile http

# separate terminal
cd KostFinder.Web
npm run dev
```

Readiness: `GET http://localhost:5144/api/facilities` and `GET http://localhost:3000/`
must both return 200.

## Credentials

Test credentials are read from environment variables only (see `.env.example`).
Never commit passwords, tokens, cookies, or browser storage state.

## Running

```powershell
# targeted test
dotnet test KostFinder.E2ETests/KostFinder.E2ETests.csproj `
  --settings KostFinder.E2ETests/KostFinder.E2ETests.runsettings `
  --filter "FullyQualifiedName~Login_ValidCredentials"

# full suite
dotnet test KostFinder.E2ETests/KostFinder.E2ETests.csproj `
  --settings KostFinder.E2ETests/KostFinder.E2ETests.runsettings
```

Override URLs per machine/CI with `TestSettings__BaseUrl` and `TestSettings__ApiBaseUrl`,
and browser options with `Playwright.LaunchOptions.*` CLI properties.

## Conventions

- Test names: `Feature_Scenario_ExpectedResult`.
- Semantic locators first; the application has no `data-testid` attributes.
- Playwright web-first assertions; no fixed sleeps or `networkidle`.
- Tests must arrange and clean up their own data.

See `PRD_E2E.md` and `E2E_TEST_PLAN.md` at the repository root for full requirements and plan.
