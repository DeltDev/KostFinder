---
name: kostfinder-e2e-tests-playwright
description: >-
  Enforces folder structure, page-object conventions, and browser E2E testing standards in KostFinder.E2ETests using Microsoft.Playwright and NUnit.
  Use whenever creating, modifying, running, debugging, or reviewing end-to-end tests, page objects, test data, or Playwright configuration in the KostFinder.E2ETests project.
---

# KostFinder.E2ETests Architecture & Guidelines

## Purpose and stack

Use this skill for browser-based end-to-end tests of .NET web applications and their frontends (React, Blazor, MVC, Razor Pages, etc.).

Default stack:
- C# and the repository's existing supported .NET target framework.
- `Microsoft.Playwright.NUnit`.
- NUnit.
- Chromium as the initial browser; add Firefox/WebKit when required by supported-browser policy or risk.

This is a browser E2E skill, not a unit-test or API-test skill. The primary workflow under test must be exercised through a real browser.

## Architectural boundary

`KostFinder.E2ETests` is the outermost **test layer**. It is not part of the production dependency graph:

- **References point inward only.** The E2E project may reference production projects (for example shared DTOs or test support), but no production project may ever reference `KostFinder.E2ETests`.
- **Public seams only.** Arrange and clean up data through supported API endpoints or explicit test-data tooling, and drive the workflow under test through the browser. Do not reach into private application services, repositories, `DbContext`, or production databases to arrange a test.
- **No internals leaking into tests.** Do not couple tests to implementation details such as EF Core state, private services, or internal identifiers. Assert on observable browser/API behavior.
- **Layer rules live elsewhere.** Folder, entity, controller, and persistence rules are owned by the sibling skills below. This skill governs E2E test code only and must not duplicate or override those rules.

## Related skills

Defer to the sibling skills for rules outside E2E test code:

- `kostfinder-tests` — unit-test naming conventions and standards in `KostFinder.Tests`.
- `kostfinder-api` — controller, routing, and storage conventions for the endpoints exercised by E2E tests.
- `kostfinder-domain`, `kostfinder-application`, `kostfinder-infrastructure` — layer boundaries, modeling, and persistence rules for production code.

## Canonical KostFinder project architecture

Keep browser E2E tests separate from `KostFinder.Tests`.

```text
KostFinder.E2ETests/
├── Setup/
│   ├── BaseTest.cs
│   ├── BrowserConfiguration.cs
│   └── TestSettings.cs
├── Pages/                    # Page Object Models
├── Components/               # Reusable UI components
├── Tests/                    # NUnit E2E scenarios
├── Models/                   # Test input/result models
├── TestData/                 # Predefined data and data providers
├── Utilities/                # Shared test utilities
├── appsettings.json
├── appsettings.Development.json
├── appsettings.Testing.json
├── KostFinder.E2ETests.runsettings
├── .env.example
├── .gitignore
├── README.md
└── KostFinder.E2ETests.csproj
```

Treat this as the canonical structure for KostFinder. Do not create extra folders such as `Fixtures`, `Drivers`, or `Factories` unless a concrete need appears.

### Folder responsibilities

- `Setup/`: test base class, browser/run configuration helpers, application settings, and lifecycle setup.
- `Pages/`: complete pages and page-level user actions.
- `Components/`: reusable UI regions such as navigation bars, search panels, pagination, and review sections.
- `Tests/`: NUnit test classes grouped by feature/workflow.
- `Models/`: strongly typed test inputs, expected results, and data transfer models used by tests.
- `TestData/`: predefined scenarios, sample values, and test-data providers.
- `Utilities/`: small shared helpers that do not belong to a page, component, or setup concern.

Do not create a class or abstraction just because a folder exists. Keep the structure lightweight.

## Test naming

E2E test names use the same three-part underscore shape as `kostfinder-tests`, adapted to user journeys:

```text
Feature_Scenario_ExpectedResult
```

| Segment | Meaning | Examples |
| :--- | :--- | :--- |
| `Feature` | The user journey or feature under test; matches the test class. | `Login`, `CreateKost`, `SearchKosts`, `DeleteKost` |
| `Scenario` | The precondition or input that varies between tests. | `ValidCredentials`, `MissingRequiredFields`, `UnauthenticatedUser` |
| `ExpectedResult` | The observable outcome. | `RedirectsToDashboard`, `ShowsValidationErrors`, `RemovesFromList` |

- Keep exactly two underscores, PascalCase, and no spaces.
- Name the state, not the test data: `Login_ValidCredentials_...`, not `Login_WithFooAtBarCom_...`.
- One primary outcome per test; split a test when outcomes differ.
- Keep the `Feature` prefix even though the class repeats it, because CI reports often show only the method name.
- Do not use `Test` prefixes or `Should_` (same rules as `kostfinder-tests`).
- Keep test classes and files per feature in `Tests/` (for example, `LoginTests.cs`, `CreateKostTests.cs`).

### Roles

When the role changes the expected result (authorization or permissions), put it in the `Scenario` segment as `As<Role>`:

```text
CreateKost_AsAdmin_PersistsAndListsKost
CreateKost_AsGuest_RedirectsToLogin
DeleteKost_AsOwner_RemovesFromList
DeleteKost_AsOtherUser_Forbidden
```

When the role is only setup, leave it out of the name and arrange it in code. Do not add a fourth segment; use NUnit `[Category("Role:Admin")]` for filtering instead. Parameterized tests are allowed when behavior is identical across inputs; NUnit appends the argument to the three-part method name (for example, `EditKost_AsAuthorizedRole_UpdatesKost("Admin")`).

## Non-negotiable rules

1. Keep E2E tests in `KostFinder.E2ETests`, not `KostFinder.Tests`.
2. Exercise the user journey through the browser. API calls may arrange or clean up test data, but must not replace the browser workflow being tested.
3. Prefer semantic locators: role, accessible name, label, placeholder, and visible text. Use test IDs when necessary.
4. Do not use arbitrary sleeps (`Task.Delay`, fixed timeout waits) as generic synchronization.
5. Use Playwright web-first assertions such as `Expect(locator).ToBeVisibleAsync()`.
6. Keep tests independent and safe to run in any order.
7. Use Playwright NUnit base classes (`PageTest` for ordinary single-page tests) and avoid sharing mutable browser pages/contexts.
8. Use a dedicated test environment and test data. Never use production credentials or production data.
9. Avoid brittle selectors tied to CSS classes, DOM nesting, generated IDs, or implementation details.
10. Use Page Object Model where it improves reuse/readability; avoid unnecessary abstraction.
11. Never silently weaken a failing test. Diagnose whether the cause is application behavior, test code, test data, environment, or a race.
12. Inspect the repository and actual UI before inventing routes, selectors, DTOs, roles, or business rules.

## AI agent workflow

### 1. Inspect

- Inspect solution/project structure, target frameworks, package versions, frontend technology, API routes, auth flow, and existing test conventions.
- Inspect `KostFinder.Tests` for reusable test data conventions, but do not put browser tests there.
- Determine how frontend, API, and database are started in local development and CI.
- Inspect accessible names/labels in the actual UI.
- Check whether test environment URLs and credentials are already configured.

### 2. Plan scenarios

For each test, identify:
- User role and preconditions.
- Data to arrange.
- Browser actions.
- Observable expected result.
- Cleanup responsibility.
- Browser coverage required.

Prioritize a few valuable end-to-end user journeys. Do not duplicate every unit/API test at browser level.

### 3. Implement

- Follow the canonical project architecture above.
- Use `PageTest` unless a test genuinely needs a different Playwright NUnit base class.
- Use page objects for page-level interactions and components for reusable UI sections.
- Keep most outcome assertions in the test.
- Keep environment values outside C# source.
- Make test data unique and cleanup scoped to records created by the test.

### 4. Execute

- Build the E2E project.
- Install browsers using the Playwright script generated by the .NET package after build.
- Run the narrowest relevant test first.
- Run the complete suite after the targeted test passes.
- Use the correct `.runsettings` file and environment variables for the target environment.

### 5. Diagnose

Follow the debugging checklist in `references/test-data-auth-debugging.md`. Do not treat a passing retry as proof that a flaky test is fixed.

### 6. Report

State files changed, scenarios covered, commands run, browser/environment used, results, assumptions, skipped coverage, and follow-up work.

## Configuration

Separate test-runner/browser configuration from application/environment configuration. Use `.runsettings` for Playwright/runner options and `appsettings*.json` plus environment variables for application URLs and secrets.

See `references/configuration-and-environments.md` for the `.runsettings` and `appsettings*.json` layouts, the CI override command, recommended keys, and the `.env.example` caution.

## Package and browser setup

Create `KostFinder.E2ETests` as a separate NUnit project, then install browsers from the Playwright script generated after build. Use package versions compatible with the repository's target framework and dependency policy.

See `references/project-setup.md` for the exact commands. Do not use `npx playwright install` for this C# project, and reinstall browser binaries after upgrading the Playwright package. Starter files live in `templates/`.

## Application lifecycle

KostFinder may have a React/Vite frontend, ASP.NET Core API, and database. The browser must reach the frontend and the frontend must reach the API.

Choose and document one strategy:
1. Developer-managed local services.
2. Test-owned local processes with readiness checks, captured logs, and reliable shutdown.
3. Containerized services (for example Docker Compose).
4. A deployed, isolated testing/staging environment.

`WebApplicationFactory` does not automatically start a separate React/Vite frontend, so it is not sufficient on its own for browser E2E. For Docker networking and CI execution, see `references/github-actions-and-docker.md`.

## Test design

- **Locators:** semantic locators first, unique and scoped; see `references/locators-assertions-and-waiting.md`.
- **Assertions and waiting:** retrying Playwright assertions, no fixed sleeps or `networkidle`; see `references/locators-assertions-and-waiting.md`.
- **Page objects and components:** see `references/page-objects-components.md`.
- **Test data and authentication:** see `references/test-data-auth-debugging.md`.
- **Browser coverage:** Chromium first; add Firefox/WebKit when the supported-browser policy or risk justifies it.

## Artifacts

Configure screenshots, traces, and video deliberately, and retain failure artifacts in CI. See `references/github-actions-and-docker.md` and `references/test-data-auth-debugging.md` for artifact and execution guidance. Do not include credentials or sensitive data in artifacts.

## Definition of done

- E2E project builds.
- Targeted test passes in the intended isolated environment.
- Main behavior is performed and verified through the browser.
- Test data is isolated and cleanup is reliable.
- No unjustified fixed sleep or brittle locator is introduced.
- Failure artifacts/logging are usable.
- Test can run independently of suite order.
- Local and CI configuration are documented.
