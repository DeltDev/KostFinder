using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class HrRecommendationsPage(IPage page, string baseUrl)
{
    private readonly IPage _page = page;
    private readonly string _baseUrl = baseUrl;

    public ILocator SearchBox => _page.GetByPlaceholder("Cari nama atau lokasi kost...");

    public Task OpenAsync() => _page.GotoAsync(_baseUrl.TrimEnd('/') + "/hr/recommendations");

    public async Task SearchAsync(string value)
    {
        await SearchBox.FillAsync(value);
        await Assertions.Expect(_page).ToHaveURLAsync(
            new System.Text.RegularExpressions.Regex(@"[?&]search=[^&]+"));
    }

    public ILocator RowByName(string name) =>
        _page.GetByRole(AriaRole.Row).Filter(new LocatorFilterOptions { HasText = name });

    public async Task ToggleAsync(string name, bool mark)
    {
        await RowByName(name).GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Menu Aksi" }).ClickAsync();
        await _page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions
        {
            Name = mark ? "Tandai HR Recommended" : "Cabut Rekomendasi",
            Exact = true
        }).ClickAsync();

        var dialog = _page.GetByRole(AriaRole.Alertdialog);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions
        {
            Name = mark ? "Ya, Rekomendasikan" : "Cabut Rekomendasi",
            Exact = true
        }).ClickAsync();
    }
}
