using KostFinder.E2ETests.Components;
using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class KostExplorerPage(IPage page, string baseUrl)
{
    public KostFilterDialog Filter { get; } = new(page);
    public KostSortDialog Sort { get; } = new(page);

    public ILocator SearchBox => page.GetByPlaceholder("Cari nama atau alamat kost...");

    public ILocator FilterButton => page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Filter Lanjutan" });

    private ILocator SortButton => page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Urutkan" });

    private ILocator OfficeCombobox => page.GetByPlaceholder("Pilih kantor...");

    public ILocator EmptyState => page.GetByText("Tidak Ada Kost yang Cocok");

    // Two buttons share this prefix ("Reset Semua" and "Reset Semua Filter").
    public ILocator ResetAllButton => page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Reset Semua", Exact = true });

    // Result cards expose their name as h3 and have no test id.
    public ILocator KostCardHeadings => page.Locator("h3");

    public Task OpenAsync() => page.GotoAsync(baseUrl.TrimEnd('/') + "/kosts");

    public ILocator KostCardByName(string name) =>
        page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = name });

    public ILocator ActiveFilterBadge(string text) =>
        page.GetByText(text, new PageGetByTextOptions { Exact = false });

    public Task OpenFilterAsync() => FilterButton.ClickAsync();

    public Task OpenSortAsync() => SortButton.ClickAsync();

    public async Task SelectOfficeAsync(string officeName)
    {
        await OfficeCombobox.ClickAsync();
        await page.GetByRole(AriaRole.Option, new PageGetByRoleOptions { Name = officeName }).ClickAsync();
    }
}
