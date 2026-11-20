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

If PowerShell 7 (`pwsh`) is not installed, use Windows PowerShell:

```powershell
powershell -ExecutionPolicy Bypass -File .\KostFinder.E2ETests\bin\Debug\net8.0\playwright.ps1 install chromium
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

## Configuration and credentials

The suite loads a local `.env` file through `DotNetEnv` when `DOTNET_ENVIRONMENT`
is **not** `Testing`. The file is git-ignored; copy `.env.example` and fill it in:

```dotenv
E2E_ADMIN_EMAIL=admin@kostfinder.com
E2E_ADMIN_PASSWORD=<dev password from IdentityDataSeeder.cs>
TestSettings__BaseUrl=http://localhost:3000
TestSettings__ApiBaseUrl=http://localhost:5144
```

Only `E2E_ADMIN_EMAIL` and `E2E_ADMIN_PASSWORD` are currently required. Other
accounts are created as throwaway users through the API.

Precedence:

| Context | `DOTNET_ENVIRONMENT` | Values come from |
|---|---|---|
| Local dev | `Development` (default) | `.env` file |
| CI / Docker | `Testing` | injected environment variables only — `.env` is never loaded |

This means the same suite runs unchanged in CI or Docker: set `DOTNET_ENVIRONMENT=Testing`
and inject `E2E_ADMIN_*`, `TestSettings__BaseUrl`, `TestSettings__ApiBaseUrl` through
the pipeline or Compose `environment:` / `env_file:`.

Never commit passwords, tokens, cookies, or browser storage state.

Inside a Docker network, use service DNS names instead of `localhost`:

```
TestSettings__BaseUrl=http://kostfinder-web:3000
TestSettings__ApiBaseUrl=http://kostfinder-api:5144
```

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

Override browser options with `Playwright.LaunchOptions.*` CLI properties, for example:

```powershell
dotnet test KostFinder.E2ETests/KostFinder.E2ETests.csproj `
  -- Playwright.LaunchOptions.Headless=true Playwright.LaunchOptions.SlowMo=0
```

## Failure artifacts

Full-page screenshots are written only for failing tests to:

```
KostFinder.E2ETests\bin\Debug\net8.0\failure-artifacts\
```

The folder is git-ignored.

## Conventions

- Test names: `Feature_Scenario_ExpectedResult`.
- Semantic locators first; the application has no `data-testid` attributes.
- Playwright web-first assertions; no fixed sleeps or `networkidle`.
- Tests must arrange and clean up their own data.

See `PRD_E2E.md` and `E2E_TEST_PLAN.md` at the repository root for full requirements and plan.
