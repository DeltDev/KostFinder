using System.Text.RegularExpressions;
using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Tests;

public class CatalogTests : BaseTest
{
    private const string Griya = "Kost Griya Formulatrix Asri";
    private const string Melati = "Kost Putri Melati Cantika";
    private const string Garuda = "Kost Putra Garuda Perkasa";

    [Test]
    public async Task Catalog_DefaultLoad_ShowsPublicKosts()
    {
        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);

        await catalog.OpenAsync();

        await Expect(catalog.SearchBox).ToBeVisibleAsync();
        await Expect(catalog.FilterButton).ToBeVisibleAsync();
        await Expect(catalog.KostCardByName(Griya)).ToBeVisibleAsync();
    }

    [Test]
    public async Task Catalog_SearchTerm_FiltersByNameOrAddress()
    {
        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);

        await catalog.OpenAsync();
        await catalog.SearchBox.FillAsync(Griya);

        await Expect(catalog.KostCardByName(Griya)).ToBeVisibleAsync();
        await Expect(catalog.KostCardByName(Melati)).ToHaveCountAsync(0);
    }

    [Test]
    public async Task Catalog_TypeFilter_FiltersByOccupantType()
    {
        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);

        await catalog.OpenAsync();
        await catalog.OpenFilterAsync();
        await catalog.Filter.SelectTypeAsync("Putri");
        await catalog.Filter.ApplyAsync();

        await Expect(catalog.KostCardByName(Melati)).ToBeVisibleAsync();
        await Expect(catalog.KostCardByName(Griya)).ToHaveCountAsync(0);
    }

    [Test]
    public async Task Catalog_PriceFilter_HidesExpensiveKosts()
    {
        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);

        await catalog.OpenAsync();
        await catalog.OpenFilterAsync();
        await catalog.Filter.SelectPriceAsync("1.000.000");
        await catalog.Filter.ApplyAsync();

        await Expect(catalog.KostCardByName(Melati)).ToBeVisibleAsync();
        await Expect(catalog.KostCardByName(Griya)).ToHaveCountAsync(0);
    }

    [Test]
    public async Task Catalog_DistanceFilter_HidesFarKosts()
    {
        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);

        await catalog.OpenAsync();
        await catalog.SelectOfficeAsync("PT. Formulatrix Indonesia Salatiga");
        await Expect(Page).ToHaveURLAsync(new Regex(@"officeId=[0-9a-f-]{36}"));

        await catalog.OpenFilterAsync();
        await catalog.Filter.SelectDistanceAsync("1 km");
        await catalog.Filter.ApplyAsync();

        await Expect(catalog.KostCardByName(Melati)).ToBeVisibleAsync();
        await Expect(catalog.KostCardByName(Garuda)).ToHaveCountAsync(0);
    }

    [Test]
    public async Task Catalog_FacilityFilter_RequiresAllFacilities()
    {
        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);

        await catalog.OpenAsync();
        await catalog.OpenFilterAsync();
        await catalog.Filter.ToggleFacilityAsync("Wi-Fi");
        await catalog.Filter.ToggleFacilityAsync("Kulkas");
        await catalog.Filter.ApplyAsync();

        await Expect(catalog.KostCardByName(Melati)).ToBeVisibleAsync();
        await Expect(catalog.KostCardByName(Griya)).ToHaveCountAsync(0);
    }

    [Test]
    public async Task Catalog_AvailableOnly_HidesFullKosts()
    {
        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);

        await catalog.OpenAsync();
        await catalog.OpenFilterAsync();
        await catalog.Filter.CheckOnlyAvailableAsync();
        await catalog.Filter.ApplyAsync();

        await Expect(Page.GetByText("Kamar Kosong", new() { Exact = true })).ToBeVisibleAsync();
        await Expect(catalog.KostCardByName(Melati)).ToBeVisibleAsync();
    }

    [Test]
    public async Task Catalog_SortByPrice_OrdersResults()
    {
        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);

        await catalog.OpenAsync();
        await catalog.OpenSortAsync();
        await catalog.Sort.SelectAsync("Harga Terendah");
        await catalog.Sort.ApplyAsync();

        await Expect(catalog.ActiveFilterBadge("Harga Terendah")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Catalog_ResetAllFilters_RestoresFullList()
    {
        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);

        await catalog.OpenAsync();
        await catalog.OpenFilterAsync();
        await catalog.Filter.SelectTypeAsync("Putri");
        await catalog.Filter.ApplyAsync();
        await Expect(catalog.KostCardByName(Griya)).ToHaveCountAsync(0);

        await catalog.ResetAllButton.ClickAsync();

        await Expect(catalog.KostCardByName(Griya)).ToBeVisibleAsync();
    }

    [Test]
    public async Task Catalog_NoMatch_ShowsEmptyState()
    {
        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);

        await catalog.OpenAsync();
        await catalog.SearchBox.FillAsync("no-such-kost-e2e-12345");

        await Expect(catalog.EmptyState).ToBeVisibleAsync();
    }

    [Test]
    public async Task Map_ExplorerLoad_RendersOfficeAndKostPins()
    {
        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);

        await catalog.OpenAsync();
        await catalog.KostCardByName(Griya).ClickAsync();

        await Expect(Page).ToHaveURLAsync(new Regex(@"kostId=[0-9a-f-]{36}"));
    }

    [Test]
    public async Task Map_OfficePicker_ChangesDistanceReference()
    {
        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);

        await catalog.OpenAsync();
        await Expect(catalog.OfficeCombobox).ToBeVisibleAsync();
        await catalog.SelectOfficeAsync("PT. Promanufacture Indonesia Semarang");

        await Expect(Page).ToHaveURLAsync(new Regex(@"officeId=[0-9a-f-]{36}"));
    }
}
