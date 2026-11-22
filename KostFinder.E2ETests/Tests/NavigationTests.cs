using System.Text.RegularExpressions;
using KostFinder.E2ETests.Setup;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Tests;

public class NavigationTests : BaseTest
{
    [Test]
    [Category("Role:Admin")]
    public async Task Navigation_PortalSidebar_OpensAllRolePages()
    {
        var user = UserForRole("Admin");
        var auth = await SeedAuthAsync(user);
        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/dashboard");

        string[] links =
        [
            "Dashboard",
            "Katalog Pencarian",
            "Kelola & Delegasi Kost",
            "Ulasan & Moderasi",
            "Pengguna & Role (RBAC)",
            "Master Fasilitas",
            "Cabang Kantor FMLX",
            "Akun Saya",
            "Review Saya"
        ];
        foreach (var label in links)
        {
            await Expect(Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = label, Exact = true }))
                .ToBeVisibleAsync();
        }

        await Expect(Page.GetByText(auth.FullName, new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(Page.GetByText(user.Email, new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
    }

    [Test]
    public async Task Navigation_SwitchToEnglish_TranslatesLogin()
    {
        // Login has no language toggle; switch on the public header first.
        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/");
        await Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Ganti ke Bahasa Inggris" }).ClickAsync();
        await Page.GetByText("English", new PageGetByTextOptions { Exact = true }).ClickAsync();

        var signIn = Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Sign in", Exact = true });
        await Expect(signIn).ToBeVisibleAsync();
        await signIn.ClickAsync();

        await Expect(Page).ToHaveURLAsync(new Regex(@"/auth/login/?$"));
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Welcome back" })).ToBeVisibleAsync();
        // Locale is pinned per Playwright context; it cannot leak into other tests.
    }
}
