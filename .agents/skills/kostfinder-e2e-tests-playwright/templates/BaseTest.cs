using Microsoft.Playwright.NUnit;

namespace KostFinder.E2ETests.Setup;

/// <summary>
/// Common base for browser tests. PageTest owns Playwright browser/context/page
/// lifecycle; do not create a second shared browser lifecycle here.
/// </summary>
public abstract class BaseTest : PageTest
{
    // Add only genuinely shared test behavior here.
    // Keep environment loading in a dedicated settings provider/helper.
}
