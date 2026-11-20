using System.Text.RegularExpressions;
using KostFinder.E2ETests.Models;
using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Tests;

public class LoginTests : BaseTest
{
    [Test]
    [Category("Role:Admin")]
    public async Task Login_ValidCredentials_RedirectsToHome()
    {
        var user = TestUser.FromEnvironment("Admin", "Admin");
        var login = new LoginPage(Page, Settings.BaseUrl);

        await login.OpenAsync();
        await login.FillEmailAsync(user.Email);
        await login.FillPasswordAsync(user.Password);
        await login.SubmitAsync();

        await Expect(Page).ToHaveURLAsync(new Regex(@"/$"));
        await Expect(Page.GetByLabel("Menu akun")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Login_InvalidCredentials_ShowsErrorToast()
    {
        var login = new LoginPage(Page, Settings.BaseUrl);

        await login.OpenAsync();
        await login.FillEmailAsync("nobody@example.test");
        await login.FillPasswordAsync("definitely-wrong");
        await login.SubmitAsync();

        await Expect(Page.GetByText("Gagal Masuk")).ToBeVisibleAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"/auth/login/?$"));
    }

    [Test]
    public async Task Login_EmptyFields_ShowsValidationErrors()
    {
        var login = new LoginPage(Page, Settings.BaseUrl);

        await login.OpenAsync();
        await login.SubmitAsync();

        await Expect(Page.GetByText("Format email tidak valid.")).ToBeVisibleAsync();
        await Expect(Page.GetByText("Password wajib diisi.")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Login_AuthenticatedUser_RedirectsToHome()
    {
        await SeedAuthAsync(TestUser.FromEnvironment("Admin", "Admin"));

        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/auth/login");

        await Expect(Page).ToHaveURLAsync(new Regex(@"/$"));
    }
}
