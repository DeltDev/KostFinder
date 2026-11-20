using KostFinder.E2ETests.Models;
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

    /// <summary>
    /// Seeds a real authenticated session for journeys where login is not the subject.
    /// The token comes from a supported API endpoint, never from committed state.
    /// </summary>
    protected async Task<AuthResult> SeedAuthAsync(TestUser user)
    {
        using var api = new ApiClient(Settings.ApiBaseUrl);
        var result = await api.LoginAsync(user);
        var seededUser = user with { Id = result.UserId, FullName = result.FullName };
        await AuthSeed.SeedAsync(Context, seededUser, result.AccessToken, result.RefreshToken);
        return result;
    }

    protected async Task<ApiClient> CreateAdminApiAsync()
    {
        var api = new ApiClient(Settings.ApiBaseUrl);
        var admin = await api.LoginAsync(TestUser.FromEnvironment("Admin", "Admin"));
        api.Authenticate(admin.AccessToken);
        return api;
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
