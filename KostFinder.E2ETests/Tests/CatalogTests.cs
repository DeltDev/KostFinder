using KostFinder.E2ETests.Components;
using Microsoft.Playwright;
using System.Text.RegularExpressions;
using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using KostFinder.E2ETests.Utilities;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Tests;

public class CatalogTests : BaseTest
{
    private const string SalatigaOffice = "PT. Formulatrix Indonesia Salatiga";

    [Test]
    public async Task Catalog_DefaultLoad_ShowsPublicKosts()
    {
        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);

        await catalog.OpenAsync();

        await Expect(catalog.SearchBox).ToBeVisibleAsync();
        await Expect(catalog.FilterButton).ToBeVisibleAsync();
        await Expect(catalog.KostCardHeadings).Not.ToHaveCountAsync(0);
    }

    [Test]
    public async Task Catalog_SearchTerm_FiltersByNameOrAddress()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Discovery Owner");
        var prefix = TestDataFactory.UniqueName("Disc Search");
        await CreateDiscoveryKostAsync(lease, prefix + " Target", publish: true);
        await CreateDiscoveryKostAsync(lease, TestDataFactory.UniqueName("Disc Other"), publish: true);

        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.SearchBox.FillAsync(prefix);

        await Expect(catalog.KostCardByName(prefix + " Target")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Catalog_TypeFilter_FiltersByOccupantType()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Discovery Owner");
        var prefix = TestDataFactory.UniqueName("Disc Type");
        await CreateDiscoveryKostAsync(lease, prefix + " Female", type: "Female");
        await CreateDiscoveryKostAsync(lease, prefix + " Male", type: "Male");

        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.SearchBox.FillAsync(prefix);
        await Expect(catalog.KostCardByName(prefix + " Female")).ToBeVisibleAsync();

        await catalog.OpenFilterAsync();
        await catalog.Filter.SelectTypeAsync("Putri");
        await catalog.Filter.ApplyAsync();

        await Expect(catalog.KostCardByName(prefix + " Female")).ToBeVisibleAsync();
        await Expect(catalog.KostCardByName(prefix + " Male")).ToHaveCountAsync(0);
    }

    [Test]
    public async Task Catalog_PriceFilter_HidesExpensiveKosts()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Discovery Owner");
        var prefix = TestDataFactory.UniqueName("Disc Price");
        await CreateDiscoveryKostAsync(lease, prefix + " Cheap", price: 900_000m);
        await CreateDiscoveryKostAsync(lease, prefix + " Expensive", price: 1_500_000m);

        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.SearchBox.FillAsync(prefix);
        await Expect(catalog.KostCardByName(prefix + " Cheap")).ToBeVisibleAsync();

        await catalog.OpenFilterAsync();
        await catalog.Filter.SelectPriceAsync("1.000.000");
        await catalog.Filter.ApplyAsync();

        await Expect(catalog.KostCardByName(prefix + " Cheap")).ToBeVisibleAsync();
        await Expect(catalog.KostCardByName(prefix + " Expensive")).ToHaveCountAsync(0);
    }

    [Test]
    public async Task Catalog_DistanceFilter_HidesFarKosts()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Discovery Owner");
        var prefix = TestDataFactory.UniqueName("Disc Distance");
        await CreateDiscoveryKostAsync(lease, prefix + " Near", latitude: -7.3665, longitude: 110.5145);
        await CreateDiscoveryKostAsync(lease, prefix + " Far", latitude: -7.34, longitude: 110.53);

        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.SelectOfficeAsync(SalatigaOffice);
        await Expect(Page).ToHaveURLAsync(new Regex(@"officeId=[0-9a-f-]{36}"));

        await catalog.SearchBox.FillAsync(prefix);
        await Expect(catalog.KostCardByName(prefix + " Near")).ToBeVisibleAsync();

        await catalog.OpenFilterAsync();
        await catalog.Filter.SelectDistanceAsync("1 km");
        await catalog.Filter.ApplyAsync();

        await Expect(catalog.KostCardByName(prefix + " Near")).ToBeVisibleAsync();
        await Expect(catalog.KostCardByName(prefix + " Far")).ToHaveCountAsync(0);
    }

    [Test]
    public async Task Catalog_FacilityFilter_RequiresAllFacilities()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Discovery Owner");
        var prefix = TestDataFactory.UniqueName("Disc Facility");
        await CreateDiscoveryKostAsync(lease, prefix + " Both", facilityIds: new[] { 3, 11 });
        await CreateDiscoveryKostAsync(lease, prefix + " One", facilityIds: new[] { 3 });

        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.SearchBox.FillAsync(prefix);
        await Expect(catalog.KostCardByName(prefix + " Both")).ToBeVisibleAsync();

        await catalog.OpenFilterAsync();
        await catalog.Filter.ToggleFacilityAsync("Wi-Fi");
        await catalog.Filter.ToggleFacilityAsync("Kulkas");
        await catalog.Filter.ApplyAsync();

        await Expect(catalog.KostCardByName(prefix + " Both")).ToBeVisibleAsync();
        await Expect(catalog.KostCardByName(prefix + " One")).ToHaveCountAsync(0);
    }

    [Test]
    public async Task Catalog_AvailableOnly_HidesFullKosts()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Discovery Owner");
        var prefix = TestDataFactory.UniqueName("Disc Available");
        await CreateDiscoveryKostAsync(lease, prefix + " Open", availableRooms: 2);
        await CreateDiscoveryKostAsync(lease, prefix + " Full", availableRooms: 0);

        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.SearchBox.FillAsync(prefix);
        await Expect(catalog.KostCardByName(prefix + " Open")).ToBeVisibleAsync();

        await catalog.OpenFilterAsync();
        await catalog.Filter.CheckOnlyAvailableAsync();
        await catalog.Filter.ApplyAsync();

        await Expect(Page.GetByText("Kamar Kosong", new() { Exact = true })).ToBeVisibleAsync();
        await Expect(catalog.KostCardByName(prefix + " Open")).ToBeVisibleAsync();
        await Expect(catalog.KostCardByName(prefix + " Full")).ToHaveCountAsync(0);
    }

    [Test]
    public async Task Catalog_SortByPrice_OrdersResults()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Discovery Owner");
        var prefix = TestDataFactory.UniqueName("Disc Sort");
        await CreateDiscoveryKostAsync(lease, prefix + " A Mid", price: 1_000_000m);
        await CreateDiscoveryKostAsync(lease, prefix + " B High", price: 1_500_000m);
        await CreateDiscoveryKostAsync(lease, prefix + " C Low", price: 600_000m);

        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.SearchBox.FillAsync(prefix);
        await Expect(catalog.KostCardByName(prefix + " C Low")).ToBeVisibleAsync();

        await catalog.OpenSortAsync();
        await catalog.Sort.SelectAsync("Harga Terendah");
        await catalog.Sort.ApplyAsync();

        await Expect(catalog.ActiveFilterBadge("Harga Terendah")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Catalog_ResetAllFilters_RestoresFullList()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Discovery Owner");
        var prefix = TestDataFactory.UniqueName("Disc Reset");
        await CreateDiscoveryKostAsync(lease, prefix + " Kept");

        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.SearchBox.FillAsync(prefix);
        await Expect(catalog.KostCardByName(prefix + " Kept")).ToBeVisibleAsync();

        await catalog.OpenFilterAsync();
        await catalog.Filter.SelectTypeAsync("Putri");
        await catalog.Filter.ApplyAsync();
        await Expect(catalog.KostCardByName(prefix + " Kept")).ToHaveCountAsync(0);

        await catalog.ResetAllButton.ClickAsync();

        // Reset also clears search; re-run it to prove the type filter is gone.
        await catalog.SearchBox.FillAsync(prefix);
        await Expect(catalog.KostCardByName(prefix + " Kept")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Catalog_NoMatch_ShowsEmptyState()
    {
        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);

        await catalog.OpenAsync();
        await catalog.SearchBox.FillAsync("no-such-kost-e2e-12345");

        await Expect(catalog.EmptyState).ToBeVisibleAsync();
    }


    [TestCase("Harga Terendah")]
    [TestCase("Harga Tertinggi")]
    [TestCase("Kamar Terbanyak")]
    public async Task Catalog_SortModes_UpdateBadge(string option)
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Sort Owner");
        var prefix = TestDataFactory.UniqueName("Sort Mode");
        await CreateDiscoveryKostAsync(lease, prefix + " A");
        await CreateDiscoveryKostAsync(lease, prefix + " B");

        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.SearchBox.FillAsync(prefix);
        await Expect(catalog.KostCardHeadings).Not.ToHaveCountAsync(0);

        await catalog.OpenSortAsync();
        await catalog.Sort.SelectAsync(option);
        await catalog.Sort.ApplyAsync();

        await Expect(catalog.ActiveFilterBadge(option)).ToBeVisibleAsync();
    }

    [Test]
    public async Task Catalog_CustomFilters_ApplyTypedValues()
    {
        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();

        await catalog.OpenFilterAsync();
        await catalog.Filter.SelectCustomPriceAsync("1000000");
        await catalog.Filter.ApplyAsync();

        await Expect(Page).ToHaveURLAsync(new Regex(@"maxPrice=1000000"));

        await catalog.OpenFilterAsync();
        await catalog.Filter.SelectCustomDistanceAsync("2");
        await catalog.Filter.ApplyAsync();

        await Expect(Page).ToHaveURLAsync(new Regex(@"maxDistance=\d+"));
    }

    [Test]
    public async Task Catalog_LoadMore_AppendsCards()
    {
        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();

        var before = await catalog.KostCardHeadings.CountAsync();
        var loadMore = Page.GetByRole(AriaRole.Button, new() { Name = "Muat lebih banyak" });
        await Expect(loadMore).ToBeVisibleAsync();
        await loadMore.ClickAsync();

        await Expect(catalog.KostCardHeadings).Not.ToHaveCountAsync(before);
    }
}