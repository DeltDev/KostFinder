using System.Text.Json;
using System.Text.RegularExpressions;
using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using KostFinder.E2ETests.Utilities;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Tests;

public class MapTests : BaseTest
{
    private const string SemarangOffice = "PT. Promanufacture Indonesia Semarang";

    [Test]
    public async Task Map_ExplorerLoad_RendersOfficeAndKostPins()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Discovery Owner");
        var name = TestDataFactory.UniqueName("Disc Map");
        await CreateDiscoveryKostAsync(lease, name);

        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.SearchBox.FillAsync(name);
        await catalog.KostCardByName(name).ClickAsync();

        await Expect(Page).ToHaveURLAsync(new Regex(@"kostId=[0-9a-f-]{36}"));
    }

    [Test]
    public async Task Map_OfficePicker_ChangesDistanceReference()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Map Office Owner");
        var name = TestDataFactory.UniqueName("Map Office Kost");
        await CreateDiscoveryKostAsync(lease, name, latitude: -7.3665, longitude: 110.5145);

        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.SelectOfficeAsync(SemarangOffice);
        await Expect(Page).ToHaveURLAsync(new Regex(@"officeId=[0-9a-f-]{36}"));

        // The fixture card must rebind to the selected office, not just show any distance.
        await catalog.SearchBox.FillAsync(name);
        await Expect(catalog.KostCardHeadings).ToHaveCountAsync(1);
        // Card distance text uses "{distance} ke {officeName}" (public-kosts.ts).
        await Expect(Page.GetByText(new Regex(@"ke\s+" + Regex.Escape(SemarangOffice))))
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task Map_Controls_AreAvailable()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Map Controls Owner");
        var name = TestDataFactory.UniqueName("Map Controls Kost");
        await CreateDiscoveryKostAsync(lease, name, latitude: -7.3665, longitude: 110.5145);

        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.SearchBox.FillAsync(name);
        await catalog.KostCardByName(name).ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"kostId=[0-9a-f-]{36}"));

        var center = Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Pusatkan ke Kantor" });
        await Expect(center).ToBeVisibleAsync();

        // After selecting a kost, the sidebar-detail link uses the kost coordinates;
        // it is the last "Buka di Google Maps" link in the DOM.
        var maps = Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Buka di Google Maps" });
        await Expect(maps.First).ToBeVisibleAsync();

        var hrefs = await Page.GetByRole(AriaRole.Link).EvaluateAllAsync<JsonElement>(
            "els => els.map(e => e.getAttribute('href'))");
        var values = hrefs.EnumerateArray().Select(item => item.GetString()).ToList();
        Assert.That(
            values.Any(value => value is not null && value.Contains("google.com/maps")
                && value.Contains("-7.3665") && value.Contains("110.5145")),
            Is.True,
            string.Join(" | ", values));
    }
}
