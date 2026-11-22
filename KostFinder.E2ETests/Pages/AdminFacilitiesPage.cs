using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Pages;

public sealed class AdminFacilitiesPage(IPage page, string baseUrl)
{
    private readonly IPage _page = page;
    private readonly string _baseUrl = baseUrl;

    public ILocator SearchBox => _page.GetByPlaceholder("Cari nama fasilitas...");

    public Task OpenAsync() => _page.GotoAsync(_baseUrl.TrimEnd('/') + "/admin/facilities");

    public ILocator RowByName(string name) =>
        _page.GetByRole(AriaRole.Row).Filter(new LocatorFilterOptions { HasText = name });

    public async Task SearchAsync(string value)
    {
        await SearchBox.FillAsync(value);
        await Expect(SearchBox).ToHaveValueAsync(value);
    }

    public Task OpenCreateAsync() =>
        _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Tambah Fasilitas" }).ClickAsync();

    public async Task FillCreateAsync(string name, string categoryLabel, string? iconLabel = null)
    {
        var dialog = _page.GetByRole(AriaRole.Dialog);

        await dialog.GetByLabel("Nama Fasilitas", new LocatorGetByLabelOptions { Exact = true }).FillAsync(name);

        await dialog.Locator("#facility-category").ClickAsync();
        await _page.GetByRole(AriaRole.Option, new PageGetByRoleOptions { Name = categoryLabel }).ClickAsync();

        // The picker defaults to Sparkles. Verify the control is present; an
        // explicit icon choice is only needed when a scenario asserts it.
        await Expect(dialog.GetByText("Ikon terpilih: Sparkles", new LocatorGetByTextOptions { Exact = false }))
            .ToBeVisibleAsync();
        if (iconLabel is not null)
        {
            await dialog.GetByRole(AriaRole.Textbox, new LocatorGetByRoleOptions { Name = "Cari ikon..." }).FillAsync(iconLabel);
            await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = iconLabel, Exact = true }).ClickAsync();
        }
    }

    public async Task CreateAsync(string name, string categoryLabel, string? iconLabel = null)
    {
        await OpenCreateAsync();
        await FillCreateAsync(name, categoryLabel, iconLabel);
        await SubmitCreateAsync();
    }

    public Task SubmitCreateAsync() =>
        _page.GetByRole(AriaRole.Dialog)
            .GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Simpan Fasilitas" }).ClickAsync();

    public async Task RenameAsync(string currentName, string newName)
    {
        await RowByName(currentName).GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Menu Aksi" }).ClickAsync();
        await _page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Ubah Fasilitas" }).ClickAsync();

        var dialog = _page.GetByRole(AriaRole.Dialog);
        await dialog.GetByLabel("Nama Fasilitas", new LocatorGetByLabelOptions { Exact = true }).FillAsync(newName);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Simpan Perubahan" }).ClickAsync();
    }

    public async Task DeleteAsync(string name)
    {
        await RowByName(name).GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Menu Aksi" }).ClickAsync();
        await _page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Hapus Fasilitas" }).ClickAsync();

        var dialog = _page.GetByRole(AriaRole.Alertdialog);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Hapus", Exact = true }).ClickAsync();
    }
}
