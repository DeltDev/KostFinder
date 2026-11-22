using KostFinder.E2ETests.Utilities;
using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class HrRecommendationsPage(IPage page, string baseUrl)
{
    private ILocator SearchBox => page.GetByPlaceholder("Cari nama atau lokasi kost...");

    public Task OpenAsync() => page.GotoAsync(baseUrl.TrimEnd('/') + "/hr/recommendations");

    public async Task SearchAsync(string value)
    {
        await SearchBox.FillAsync(value);
        await Assertions.Expect(page).ToHaveURLAsync(
            E2ERegularExpressions.SearchQuery());
    }

    public ILocator RowByName(string name) =>
        page.GetByRole(AriaRole.Row).Filter(new LocatorFilterOptions { HasText = name });

    public async Task ToggleAsync(string name, bool mark)
    {
        await RowByName(name).GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Menu Aksi" }).ClickAsync();
        await page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions
        {
            Name = mark ? "Tandai HR Recommended" : "Cabut Rekomendasi",
            Exact = true
        }).ClickAsync();

        var dialog = page.GetByRole(AriaRole.Alertdialog);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions
        {
            Name = mark ? "Ya, Rekomendasikan" : "Cabut Rekomendasi",
            Exact = true
        }).ClickAsync();
    }
}
