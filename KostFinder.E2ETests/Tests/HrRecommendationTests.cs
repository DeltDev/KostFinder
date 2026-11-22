using System.Text.RegularExpressions;
using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using KostFinder.E2ETests.Utilities;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Tests;

public class HrRecommendationTests : BaseTest
{
    [Test]
    public async Task HrRecommendation_AsHr_TogglesBadgeVisibleInCatalog()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "Recommendation Admin", seedBrowserAuth: false);
        var name = TestDataFactory.UniqueName("HR Recommended Kost");
        var kostId = await CreateDiscoveryKostAsync(adminLease, name);
        await SeedAuthAsync(UserForRole("HumanResources"));

        var page = new HrRecommendationsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await page.SearchAsync(name);
        await Expect(page.RowByName(name)).ToBeVisibleAsync();

        await page.ToggleAsync(name, mark: true);
        await Expect(Page.GetByText("Ditandai Rekomendasi HR", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();

        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/kosts/" + kostId);
        await Expect(Page.GetByText("Rekomendasi HR", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();

        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.SearchBox.FillAsync(name);
        await Expect(catalog.KostCardHeadings).ToHaveCountAsync(1);
        await Expect(Page.GetByText("HR", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
    }

    [Test]
    public async Task HrRecommendation_AsHr_RemovesRecommendation()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "Unmark Admin", seedBrowserAuth: false);
        var name = TestDataFactory.UniqueName("Unmark Kost");
        var kostId = await CreateDiscoveryKostAsync(adminLease, name);
        await adminLease.Api.SetRecommendationAsync(kostId, true);
        await SeedAuthAsync(UserForRole("HumanResources"));

        var page = new HrRecommendationsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await page.SearchAsync(name);
        await Expect(page.RowByName(name)).ToBeVisibleAsync();

        await page.ToggleAsync(name, mark: false);
        await Expect(Page.GetByText("Rekomendasi Dicabut", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();

        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/kosts/" + kostId);
        await Expect(Page.GetByText("Rekomendasi HR", new PageGetByTextOptions { Exact = true })).ToHaveCountAsync(0);
    }

    [Test]
    public async Task HrRecommendation_AsOwner_ActionUnavailable()
    {
        await SeedAuthAsync(UserForRole("KostOwner"));
        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/hr/recommendations");
        await Expect(Page).ToHaveURLAsync(new Regex(@"/dashboard/?$"));
        await Expect(Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Rekomendasi Kos HR" })).ToHaveCountAsync(0);
    }

    [Test]
    public async Task HrRecommendation_AsUser_RedirectedFromHrPortal()
    {
        await SeedAuthAsync(UserForRole("User"));
        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/hr/recommendations");
        // HR guard sends User to /dashboard; dashboard guard then sends non-portal roles to /.
        await Expect(Page).ToHaveURLAsync(new Regex(@"/$"));
    }

    [Test]
    public async Task HrRecommendation_AsAdmin_ActionUnavailable()
    {
        await SeedAuthAsync(UserForRole("Admin"));
        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/hr/recommendations");
        await Expect(Page).ToHaveURLAsync(new Regex(@"/dashboard/?$"));
    }

    [Test]
    public async Task HrRecommendation_AsGuest_RedirectsToLogin()
    {
        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/hr/recommendations");
        await Expect(Page).ToHaveURLAsync(new Regex(@"/auth/login\?redirect="));
    }
}
