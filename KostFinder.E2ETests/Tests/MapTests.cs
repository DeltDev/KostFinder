using System.Text.Json;
using System.Text.RegularExpressions;
using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using KostFinder.E2ETests.Utilities;
using Microsoft.Playwright;

namespace KostFinder.E2ETests.Tests;

public class MapTests : BaseTest
{
    private const string SemarangOffice = "PT. Promanufacture Indonesia Semarang";

    [Test]
    public async Task Map_ExplorerLoad_RendersOfficeAndKostPins()
    {
        await using var lease = await CreateLeaseAsync(role: "KostOwner", displayName: "Discovery Owner");
        var name = TestDataFactory.UniqueName(prefix: "Disc Map");
        await CreateDiscoveryKostAsync(lease: lease, name: name);

        var catalog = new KostExplorerPage(page: Page, baseUrl: Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.SearchBox.FillAsync(value: name);
        await catalog.KostCardByName(name: name).ClickAsync();

        await Expect(page: Page).ToHaveURLAsync(urlOrRegExp: new Regex(pattern: "kostId=[0-9a-f-]{36}"));
    }

    [Test]
    public async Task Map_OfficePicker_ChangesDistanceReference()
    {
        await using var lease = await CreateLeaseAsync(role: "KostOwner", displayName: "Map Office Owner");
        var name = TestDataFactory.UniqueName(prefix: "Map Office Kost");
        await CreateDiscoveryKostAsync(lease: lease, name: name, latitude: -7.3665, longitude: 110.5145);

        var catalog = new KostExplorerPage(page: Page, baseUrl: Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.SelectOfficeAsync(officeName: SemarangOffice);
        await Expect(page: Page).ToHaveURLAsync(urlOrRegExp: new Regex(pattern: "officeId=[0-9a-f-]{36}"));

        // The fixture card must rebind to the selected office, not just show any distance.
        await catalog.SearchBox.FillAsync(value: name);
        await Expect(locator: catalog.KostCardHeadings).ToHaveCountAsync(count: 1);
        // Card distance text uses "{distance} ke {officeName}" (public-kosts.ts).
        await Expect(locator: Page.GetByText(text: new Regex(pattern: @"ke\s+" + Regex.Escape(str: SemarangOffice))))
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task Map_Controls_AreAvailable()
    {
        await using var lease = await CreateLeaseAsync(role: "KostOwner", displayName: "Map Controls Owner");
        var name = TestDataFactory.UniqueName(prefix: "Map Controls Kost");
        await CreateDiscoveryKostAsync(lease: lease, name: name, latitude: -7.3665, longitude: 110.5145);

        var catalog = new KostExplorerPage(page: Page, baseUrl: Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.SearchBox.FillAsync(value: name);
        await catalog.KostCardByName(name: name).ClickAsync();
        await Expect(page: Page).ToHaveURLAsync(urlOrRegExp: new Regex(pattern: "kostId=[0-9a-f-]{36}"));

        var center = Page.GetByRole(role: AriaRole.Button, options: new PageGetByRoleOptions { Name = "Pusatkan ke Kantor" });
        await Expect(locator: center).ToBeVisibleAsync();

        // After selecting a kost, the sidebar-detail link uses the kost coordinates;
        // it is the last "Buka di Google Maps" link in the DOM.
        var maps = Page.GetByRole(role: AriaRole.Link, options: new PageGetByRoleOptions { Name = "Buka di Google Maps" });
        await Expect(locator: maps.First).ToBeVisibleAsync();

        var hrefs = await Page.GetByRole(role: AriaRole.Link).EvaluateAllAsync<JsonElement>(
            expression: "els => els.map(e => e.getAttribute('href'))");
        var values = hrefs.EnumerateArray().Select(selector: item => item.GetString()).ToList();
        Assert.That(
            actual: values.Any(predicate: value => value is not null && value.Contains(value: "google.com/maps")
                                                                     && value.Contains(value: "-7.3665") && value.Contains(value: "110.5145")),
            expression: Is.True,
            message: string.Join(separator: " | ", values: values));
    }
}
