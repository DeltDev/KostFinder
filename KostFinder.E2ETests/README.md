# KostFinder.E2ETests

Browser end-to-end tests for KostFinder (NUnit + `Microsoft.Playwright.NUnit`, Chromium).
Coverage: 123 scenarios across auth, discovery, kost/room management, reviews,
my reviews, HR recommendations, admin master data, dashboards, and navigation/locale.

`MyReviewsTests` covers `/my-reviews` (and the `/account/reviews` alias): role-access
matrix for Admin, HR, KostOwner and User, plus all-input create/edit journeys
(`PRD_E2E.md` §5 F12 / `E2E_TEST_PLAN.md` Phase 7).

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

The connection-string variable must be set in the shell that starts the API;
`.runsettings` only affects the test process. A relative `Data Source` resolves
against the API project directory — prefer an absolute path to avoid ambiguity.
On first start EF Core creates the SQLite file, applies migrations, and seeds
accounts/reference data, so no manual database setup is needed.

## Configuration and credentials

The suite loads a local `.env` file through `DotNetEnv` when `DOTNET_ENVIRONMENT`
is **not** `Testing`. The file is git-ignored; copy `.env.example` and fill it in:

```dotenv
TestSettings__BaseUrl=http://localhost:3000
TestSettings__ApiBaseUrl=http://localhost:5144
E2E_ADMIN_EMAIL=admin@kostfinder.com
E2E_ADMIN_PASSWORD=<dev password from IdentityDataSeeder.cs>
E2E_HR_EMAIL=hr@kostfinder.com
E2E_HR_PASSWORD=<dev password from IdentityDataSeeder.cs>
E2E_OWNER_EMAIL=kostowner@kostfinder.com
E2E_OWNER_PASSWORD=<dev password from IdentityDataSeeder.cs>
E2E_USER_EMAIL=user@kostfinder.com
E2E_USER_PASSWORD=<dev password from IdentityDataSeeder.cs>
```

All four role accounts are used. They are stable accounts and are **never deleted**
by the suite. Kosts, rooms, reviews, facilities, and offices created by a test are
tracked by `TestLease` and cleaned up through the API. Tests that create a second
identity of the same role (owner-vs-owner scoping) or mutate an account
(name/password change) still use throwaway users created through the Admin API.

Tests pin the Indonesian locale by default via `AddInitScriptAsync`. The English
toggle scenario switches it from the public header, since `/auth/login` has no
language control in the current source.

The app stores auth in `localStorage["kostfinder_auth"]` version 2
(`token`, `user`, `isAuthenticated`); the refresh token lives in the HttpOnly
cookie `kostfinder_refresh_token` and is not in the login JSON. Guards append
`?redirect=<original path>` to `/auth/login`; after a successful login the app
returns there. The review write CTA now uses the same mechanism, passing the
kost detail path as the relative `redirect` value. The test auth seed mirrors
this state.

Precedence:

| Context | `DOTNET_ENVIRONMENT` | Values come from |
|---|---|---|
| Local dev | `Development` (default) | `.env` file |
| CI / Docker | `Testing` | injected environment variables only — `.env` is never loaded |

This means the same suite runs unchanged in CI or Docker: set `DOTNET_ENVIRONMENT=Testing`
and inject `E2E_ADMIN_*`, `E2E_HR_*`, `E2E_OWNER_*`, `E2E_USER_*`,
`TestSettings__BaseUrl`, `TestSettings__ApiBaseUrl` through the pipeline or Compose
`environment:` / `env_file:`.

Never commit passwords, tokens, cookies, or browser storage state.

Inside a Docker network, use service DNS names instead of `localhost`:

```
TestSettings__BaseUrl=http://kostfinder-web:3000
TestSettings__ApiBaseUrl=http://kostfinder-api:5144
```

The suite is currently operated **manually**; CI is intentionally out of scope for
this run. The precedence rules above still apply if CI is added later.

## Running

```powershell
# targeted test
dotnet test KostFinder.E2ETests/KostFinder.E2ETests.csproj `
  --settings KostFinder.E2ETests/KostFinder.E2ETests.runsettings `
  --filter "FullyQualifiedName~Login_ValidCredentials"

# one feature
dotnet test KostFinder.E2ETests/KostFinder.E2ETests.csproj `
  --settings KostFinder.E2ETests/KostFinder.E2ETests.runsettings `
  --filter "FullyQualifiedName~OfficeManagementTests"

# full suite (123 tests)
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

The folder is git-ignored. Set `E2E_TRACE=1` to record a Playwright trace; for a
failing test it is written as `<test-name>.zip` beside the screenshot. Passing
tests stop tracing without writing a file.

## Conventions

- Test names: `Feature_Scenario_ExpectedResult` — exactly two underscores, matching the test class.
- When role changes the outcome, use `As<Role>` in the Scenario segment; role-only
  setup goes in `[Category("Role:<Role>")]`.
- Semantic locators first; the application has no `data-testid` attributes.
- Playwright web-first assertions; no fixed sleeps or `networkidle`.
- Search-bearing pages wait for the debounced `?search=` URL before opening a row
  action menu, so the click never targets a stale row.
- Tests must arrange and clean up their own data (including UI-created records:
  capture the id and add it to the lease).

See `PRD_E2E.md` and `E2E_TEST_PLAN.md` in this directory (`KostFinder.E2ETests/`)
for full requirements and plan.
