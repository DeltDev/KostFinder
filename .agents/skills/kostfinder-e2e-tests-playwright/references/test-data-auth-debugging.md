# Test data, authentication, and debugging

Starter files: `templates/LoginTests.cs`.

## Test data

- Use a dedicated test database/environment.
- Arrange data through supported API endpoints or explicit test-data tooling when appropriate.
- The user journey under test must still happen in the browser.
- Generate unique data for concurrent tests.
- Track created IDs and clean up only data created by the current test.
- Make cleanup resilient to test failure.
- Do not depend on test ordering or mutable shared seed records.

## Authentication

Test critical login/logout flows through the UI. For unrelated authenticated workflows, a supported test-only authentication setup may avoid repeating login in every test. Never bypass authorization checks when authorization is the subject of the test. Do not assume the application's token storage implementation.

Use test-only credentials supplied through environment variables or secret stores. Never commit credentials, cookies, tokens, or browser storage state.

## Debugging

On failure:
1. Read the first meaningful exception/assertion.
2. Inspect the locator and page state.
3. Inspect trace and screenshot.
4. Inspect console errors and failed requests.
5. Inspect frontend/API logs and service health.
6. Classify the failure: application, test, data, environment, or race.
7. Fix the cause and rerun the targeted test, then the suite.

Do not automatically add sleeps, broaden selectors, remove assertions, or increase all timeouts. A passing retry does not prove a flaky test is fixed.

Configure screenshots/traces/video according to the installed `Microsoft.Playwright.NUnit` package version and test runner capabilities. Retain failure artifacts in CI where practical, and ensure they do not expose secrets.
