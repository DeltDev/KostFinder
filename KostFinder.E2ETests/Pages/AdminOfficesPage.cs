using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Pages;

public sealed class AdminOfficesPage(IPage page, string baseUrl)
{
    private readonly IPage _page = page;
    private readonly string _baseUrl = baseUrl;

    public ILocator SearchBox => _page.GetByPlaceholder("Cari nama, kota, atau alamat...");

    public Task OpenAsync() => _page.GotoAsync(_baseUrl.TrimEnd('/') + "/admin/office");

    public ILocator CardByName(string name) =>
        _page.GetByText(name, new PageGetByTextOptions { Exact = true });

    public async Task SearchAsync(string value)
    {
        await SearchBox.FillAsync(value);
        await Expect(SearchBox).ToHaveValueAsync(value);
    }

    public async Task CreateAsync(
        string name,
        string city,
        string address,
        string latitude,
        string longitude,
        string? gmapsUrl = null)
    {
        await _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Tambah Cabang" }).ClickAsync();
        var dialog = _page.GetByRole(AriaRole.Dialog);

        await dialog.GetByLabel("Nama Kantor", new LocatorGetByLabelOptions { Exact = true }).FillAsync(name);
        await dialog.GetByLabel("Kota", new LocatorGetByLabelOptions { Exact = true }).FillAsync(city);
        await dialog.GetByLabel("Alamat Lengkap", new LocatorGetByLabelOptions { Exact = true }).FillAsync(address);
        if (gmapsUrl is not null)
        {
            await dialog.GetByLabel("Tautan Google Maps (Opsional)", new LocatorGetByLabelOptions { Exact = true }).FillAsync(gmapsUrl);
        }

        await dialog.GetByLabel("Latitude", new LocatorGetByLabelOptions { Exact = true }).FillAsync(latitude);
        await dialog.GetByLabel("Longitude", new LocatorGetByLabelOptions { Exact = true }).FillAsync(longitude);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Simpan", Exact = true }).ClickAsync();
    }

    public async Task SetStatusAsync(string name, string statusLabel)
    {
        await OpenActionsAsync(name);
        await _page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Ubah Data" }).ClickAsync();

        var dialog = _page.GetByRole(AriaRole.Dialog);
        await dialog.Locator("#edit-office-status").ClickAsync();
        await _page.GetByRole(AriaRole.Option, new PageGetByRoleOptions { Name = statusLabel, Exact = true }).ClickAsync();
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Simpan Perubahan" }).ClickAsync();
    }

    public async Task DeleteAsync(string name)
    {
        await OpenActionsAsync(name);
        await _page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Hapus Cabang" }).ClickAsync();

        var dialog = _page.GetByRole(AriaRole.Alertdialog);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Hapus Cabang", Exact = true }).ClickAsync();
    }

    public Task UndoDeleteAsync() =>
        _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Urungkan" }).ClickAsync();

    private async Task OpenActionsAsync(string name)
    {
        // Callers filter by the unique office name first, so the page has one card.
        await Expect(CardByName(name)).ToBeVisibleAsync();
        await _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Menu Aksi" }).First.ClickAsync();
    }
}
