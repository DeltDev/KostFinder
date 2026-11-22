using KostFinder.E2ETests.Components;
using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class KostExplorerPage(IPage page, string baseUrl)
{
    private readonly IPage _page = page;
    private readonly string _baseUrl = baseUrl;

    public KostFilterDialog Filter { get; } = new(page);
    public KostSortDialog Sort { get; } = new(page);

    public ILocator SearchBox => _page.GetByPlaceholder("Cari nama atau alamat kost...");

    public ILocator FilterButton => _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Filter Lanjutan" });

    public ILocator SortButton => _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Urutkan" });

    public ILocator OfficeCombobox => _page.GetByPlaceholder("Pilih kantor...");

    public ILocator EmptyState => _page.GetByText("Tidak Ada Kost yang Cocok");

    // Two buttons share this prefix ("Reset Semua" and "Reset Semua Filter").
    public ILocator ResetAllButton => _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Reset Semua", Exact = true });

    // Result cards expose their name as h3 and have no test id.
    public ILocator KostCardHeadings => _page.Locator("h3");

    public Task OpenAsync() => _page.GotoAsync(_baseUrl.TrimEnd('/') + "/kosts");

    public ILocator KostCardByName(string name) =>
        _page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = name });

    public ILocator ActiveFilterBadge(string text) =>
        _page.GetByText(text, new PageGetByTextOptions { Exact = false });

    public Task OpenFilterAsync() => FilterButton.ClickAsync();

    public Task OpenSortAsync() => SortButton.ClickAsync();

    public async Task SelectOfficeAsync(string officeName)
    {
        await OfficeCombobox.ClickAsync();
        await _page.GetByRole(AriaRole.Option, new PageGetByRoleOptions { Name = officeName }).ClickAsync();
    }
}
