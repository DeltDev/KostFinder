using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Tests;

[TestFixture]
[NonParallelizable] // Remove after account/data isolation is confirmed.
public sealed class LoginTests : BaseTest
{
    [Test]
    public async Task Login_InvalidCredentials_ShowsValidationError()
    {
        // Pin the locale so text assertions are deterministic; the app defaults to Indonesian.
        await Page.AddInitScriptAsync(
            "localStorage.setItem('kostfinder-locale', JSON.stringify({ state: { locale: 'en' }, version: 0 }));");

        var settings = TestSettings.Load();
        settings.Validate();

        var loginPage = new LoginPage(Page);
        await loginPage.OpenAsync(settings.BaseUrl!);
        await loginPage.SubmitCredentialsAsync(
            "invalid-user@example.test",
            "invalid-test-password");

        // The login error is a Base UI toast rendered with role="dialog".
        var toast = Page.GetByRole(
            Microsoft.Playwright.AriaRole.Dialog,
            new() { Name = "Sign-In Failed" });

        await Expect(toast).ToBeVisibleAsync();
        await Expect(toast).ToContainTextAsync("Incorrect email or password");
    }
}
