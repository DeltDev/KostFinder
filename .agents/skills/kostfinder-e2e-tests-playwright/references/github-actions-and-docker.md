# GitHub Actions and Docker execution

Starter files: `templates/e2e-tests.yml`, `templates/docker-compose.e2e.yml`.

## GitHub Actions

A CI runner must:
1. Check out source.
2. Install the required .NET SDK.
3. Restore/build the E2E project.
4. Install Playwright browsers and Linux dependencies.
5. Start or connect to the frontend, API, and dedicated test database.
6. Wait for readiness.
7. Run tests with Testing environment and CI browser overrides.
8. Upload test results and failure artifacts.

Example workflow skeleton:

```yaml
name: E2E Tests

on:
  pull_request:
  push:
    branches: [main]

jobs:
  e2e:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4

      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: 8.0.x

      - name: Build E2E project
        run: dotnet build KostFinder.E2ETests/KostFinder.E2ETests.csproj

      - name: Install Chromium
        run: |
          pwsh KostFinder.E2ETests/bin/Debug/net8.0/playwright.ps1 install --with-deps chromium

      # Start/deploy frontend, API and isolated test database here.
      # Wait for health/readiness endpoints before running tests.

      - name: Run E2E tests
        run: |
          dotnet test KostFinder.E2ETests/KostFinder.E2ETests.csproj \
            --settings KostFinder.E2ETests/KostFinder.E2ETests.runsettings \
            -- Playwright.LaunchOptions.Headless=true Playwright.LaunchOptions.SlowMo=0
        env:
          DOTNET_ENVIRONMENT: Testing
          TestSettings__BaseUrl: ${{ vars.E2E_BASE_URL }}
          TestSettings__ApiBaseUrl: ${{ vars.E2E_API_BASE_URL }}
```

The example uses major-version GitHub Actions references as a template; review and pin actions according to your repository's security policy. The application startup/deployment step is intentionally left to the actual solution architecture.

## Deployed testing environment

The E2E runner can test an isolated staging/test deployment. Set the frontend and API URLs through CI variables/environment variables. The application and database must be reachable from the runner. Never point tests at production.

## Docker networking

When the E2E runner and application are in the same Docker Compose network, use service DNS names, not `localhost`.

Example:

```yaml
services:
  kostfinder-web:
    image: your-kostfinder-web-image
    ports:
      - "8080:80"

  kostfinder-api:
    image: your-kostfinder-api-image
    ports:
      - "8081:8080"

  e2e:
    build:
      context: .
      dockerfile: KostFinder.E2ETests/Dockerfile
    depends_on:
      - kostfinder-web
      - kostfinder-api
    environment:
      DOTNET_ENVIRONMENT: Testing
      TestSettings__BaseUrl: http://kostfinder-web:80
      TestSettings__ApiBaseUrl: http://kostfinder-api:8080
```

`depends_on` alone does not guarantee the services are ready. Add health checks and/or explicit readiness polling before running tests.

Inside `e2e`, `localhost` refers to the test container itself. `kostfinder-web` and `kostfinder-api` resolve through the Compose network.

## Dockerfile concept

Use a .NET SDK image to build/test and a compatible Playwright browser image or install the matching browser dependencies. The browser binaries and OS dependencies must match the Playwright package version and container OS.

Do not copy a Dockerfile from a different Playwright version without checking compatibility. The Playwright project publishes versioned container images; align the image tag with the installed Playwright version when using an official image.

## Artifacts

Publish TRX results, traces, screenshots, and logs as CI artifacts when available. Ensure artifact collection runs even when tests fail. Do not upload secrets, authentication state, or sensitive user data.
