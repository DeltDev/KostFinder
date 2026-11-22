using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class ManageReviewsPage(IPage page, string baseUrl)
{
    private readonly IPage _page = page;
    private readonly string _baseUrl = baseUrl;

    public ILocator SearchBox => _page.GetByPlaceholder("Cari berdasarkan nama, kost, atau ulasan...");

    public Task OpenAsync() => _page.GotoAsync(_baseUrl.TrimEnd('/') + "/manage/reviews");

    public async Task SearchAsync(string value)
    {
        // This page keeps the search term in component state, not in the URL.
        await SearchBox.FillAsync(value);
        await Assertions.Expect(SearchBox).ToHaveValueAsync(value);
    }

    public ILocator RowByComment(string comment) =>
        _page.GetByRole(AriaRole.Row).Filter(new LocatorFilterOptions() { HasText = comment });

    public async Task DeleteAsync(string comment)
    {
        await RowByComment(comment).GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Menu Aksi" }).ClickAsync();
        await _page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Hapus Ulasan" }).ClickAsync();

        var dialog = _page.GetByRole(AriaRole.Alertdialog);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Hapus Ulasan" }).ClickAsync();
    }

    public async Task FilterRatingAsync(string optionLabel)
    {
        await _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Filter", Exact = true }).ClickAsync();

        var dialog = _page.GetByRole(AriaRole.Dialog);
        await dialog.Locator("#rating-filter").ClickAsync();
        await _page.GetByRole(AriaRole.Option, new PageGetByRoleOptions { Name = optionLabel, Exact = true }).ClickAsync();
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Terapkan Filter" }).ClickAsync();
    }
}
