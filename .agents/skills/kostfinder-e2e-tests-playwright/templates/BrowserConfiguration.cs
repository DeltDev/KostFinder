namespace KostFinder.E2ETests.Setup;

/// <summary>
/// Optional strongly typed representation for code that needs to inspect
/// browser settings. When Microsoft.Playwright.NUnit reads browser options
/// directly from .runsettings, avoid maintaining a duplicate source of truth.
/// </summary>
public sealed class BrowserConfiguration
{
    public string BrowserName { get; init; } = "chromium";
    public bool Headless { get; init; }
    public float SlowMo { get; init; }
    public float ExpectTimeout { get; init; } = 5000;
}
