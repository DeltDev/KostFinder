# Templates

These are starting points, not a drop-in compiled KostFinder test project.

Before using:
- Replace package version placeholders with approved versions.
- Confirm target framework.
- Confirm actual routes, labels, accessible roles, and expected messages.
- Supply URLs and credentials through environment variables/secrets.
- Start the frontend, API, and dedicated test database.
- Add readiness checks and a deliberate artifact-retention strategy.
- Review the GitHub Actions version pins and Docker image tags against repository policy.

The `.runsettings` sample uses local headed mode (Headless=false, SlowMo=300). CI overrides those Playwright NUnit options via CLI. The Playwright .NET NUnit runner supports Playwright settings in `.runsettings`; consult official documentation for version-specific keys.
