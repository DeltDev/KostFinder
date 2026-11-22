using System.Text.RegularExpressions;
using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Tests;

public class RouteGuardTests : BaseTest
{
    [TestCase("/dashboard")]
    [TestCase("/manage/kosts")]
    [TestCase("/hr/recommendations")]
    [TestCase("/admin/users")]
    [TestCase("/profile")]
    public async Task RouteGuard_UnauthenticatedUser_RedirectsToLogin(string path)
    {
        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + path);

        // Guards now round-trip the original path via ?redirect=.
        await Expect(Page).ToHaveURLAsync(new Regex(@"/auth/login\?redirect="));
    }

    [Test]
    public async Task RouteGuard_RedirectParam_ReturnsToOriginalRoute()
    {
        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/profile");
        await Expect(Page).ToHaveURLAsync(new Regex(@"/auth/login\?redirect=%2Fprofile"));

        var admin = UserForRole("Admin");
        var login = new LoginPage(Page, Settings.BaseUrl);
        await login.FillEmailAsync(admin.Email);
        await login.FillPasswordAsync(admin.Password);
        await login.SubmitAsync();

        await Expect(Page).ToHaveURLAsync(new Regex(@"/profile/?$"));
    }

    [Test]
    public async Task RouteGuard_UserRole_RedirectedFromAdminPortal()
    {
        await SeedAuthAsync(UserForRole("User"));

        // Admin guard redirects to /dashboard, then the dashboard guard sends
        // non-portal roles to /. The browser's final observable URL is /.
        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/admin/users");
        await Expect(Page).ToHaveURLAsync(new Regex(@"/$"));
    }

    [Test]
    public async Task RouteGuard_OwnerRole_RedirectedFromHrPortal()
    {
        await SeedAuthAsync(UserForRole("KostOwner"));

        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/hr/recommendations");

        await Expect(Page).ToHaveURLAsync(new Regex(@"/dashboard/?$"));
    }
}
