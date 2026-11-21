using System.Text.RegularExpressions;
using KostFinder.E2ETests.Components;
using KostFinder.E2ETests.Models;
using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Tests;

public class LogoutTests : BaseTest
{
    [Test]
    public async Task Logout_AuthenticatedUser_ClearsSessionAndRedirects()
    {
        var user = TestUser.FromEnvironment("Admin", "Admin");
        var login = new LoginPage(Page, Settings.BaseUrl);
        var header = new PublicHeader(Page);

        await login.OpenAsync();
        await login.FillEmailAsync(user.Email);
        await login.FillPasswordAsync(user.Password);
        await login.SubmitAsync();
        await Expect(header.AccountMenu).ToBeVisibleAsync();

        await header.LogoutAsync();

        await Expect(Page).ToHaveURLAsync(new Regex(@"/$"));
        await Expect(header.LoginButton).ToBeVisibleAsync();

        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/profile");
        await Expect(Page).ToHaveURLAsync(new Regex(@"/auth/login(\?redirect=.*)?$"));
    }
}
