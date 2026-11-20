using KostFinder.E2ETests.Utilities;
using Microsoft.Playwright.NUnit;
using NUnit.Framework.Interfaces;

namespace KostFinder.E2ETests.Setup;

public abstract class BaseTest : PageTest
{
    protected TestSettings Settings { get; private set; } = null!;

    protected virtual string Locale => "id";

    [SetUp]
    public async Task BaseSetupAsync()
    {
        Settings = TestSettings.Load();
        await LocaleSeed.SeedAsync(Context, Locale);
    }

    [TearDown]
    public async Task CaptureFailureArtifactsAsync()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status != TestStatus.Failed)
        {
            return;
        }

        try
        {
            var directory = Path.Combine(TestContext.CurrentContext.WorkDirectory, "failure-artifacts");
            Directory.CreateDirectory(directory);
            var safeName = string.Concat(TestContext.CurrentContext.Test.Name.Split(Path.GetInvalidFileNameChars()));
            await Page.ScreenshotAsync(new Microsoft.Playwright.PageScreenshotOptions
            {
                Path = Path.Combine(directory, safeName + ".png"),
                FullPage = true
            });
        }
        catch
        {
            // Never mask the original test failure.
        }
    }
}
