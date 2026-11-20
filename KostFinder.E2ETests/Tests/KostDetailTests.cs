using System.Text.RegularExpressions;
using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Tests;

public class KostDetailTests : BaseTest
{
    private const string Griya = "Kost Griya Formulatrix Asri";

    [Test]
    public async Task KostDetail_PublicKost_ShowsRoomsFacilitiesAndPrice()
    {
        var kostId = await GetGriyaIdFromCatalogAsync();
        var detail = new KostDetailPage(Page, Settings.BaseUrl);

        await detail.OpenAsync(kostId);

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = Griya })).ToBeVisibleAsync();
        await Expect(detail.Overview).ToBeVisibleAsync();
        await Expect(detail.RoomsSection).ToBeVisibleAsync();
    }

    [Test]
    public async Task KostDetail_WhatsAppButton_OpensPrefilledMessage()
    {
        var kostId = await GetGriyaIdFromCatalogAsync();
        var detail = new KostDetailPage(Page, Settings.BaseUrl);

        await detail.OpenAsync(kostId);
        await Expect(detail.WhatsAppLink).ToBeVisibleAsync();

        var href = await detail.WhatsAppLink.GetAttributeAsync("href");

        Assert.That(href, Does.StartWith("https://wa.me/"));
        Assert.That(href, Does.Contain(Uri.EscapeDataString(Griya)));
    }

    [Test]
    public async Task KostDetail_UnknownId_ShowsNotFound()
    {
        var detail = new KostDetailPage(Page, Settings.BaseUrl);

        await detail.OpenAsync(Guid.NewGuid().ToString());

        // A missing kost triggers TanStack Query retries before the not-found UI renders.
        await Expect(detail.NotFound).ToBeVisibleAsync(new() { Timeout = 15000 });
    }

    private async Task<string> GetGriyaIdFromCatalogAsync()
    {
        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.KostCardByName(Griya).ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"kostId=[0-9a-f-]{36}"));
        return Regex.Match(Page.Url, @"kostId=([0-9a-f-]{36})").Groups[1].Value;
    }
}
