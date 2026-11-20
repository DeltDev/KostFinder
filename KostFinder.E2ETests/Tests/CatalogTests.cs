using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Tests;

public class CatalogTests : BaseTest
{
    [Test]
    public async Task Catalog_DefaultLoad_ShowsPublicKosts()
    {
        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);

        await catalog.OpenAsync();

        await Expect(catalog.SearchBox).ToBeVisibleAsync();
        await Expect(catalog.FilterButton).ToBeVisibleAsync();
        await Expect(catalog.KostCardByName("Kost Griya Formulatrix Asri")).ToBeVisibleAsync();
    }
}
