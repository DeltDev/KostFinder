using KostFinder.E2ETests.Utilities;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Pages;

public sealed class AdminOfficesPage(IPage page, string baseUrl)
{
    private ILocator SearchBox => page.GetByPlaceholder("Cari nama, kota, atau alamat...");

    public Task OpenAsync() => page.GotoAsync(baseUrl.TrimEnd('/') + "/admin/office");

    public ILocator CardByName(string name) =>
        page.GetByText(name, new PageGetByTextOptions { Exact = true });

    public async Task SearchAsync(string value)
    {
        await SearchBox.FillAsync(value);
        await Expect(SearchBox).ToHaveValueAsync(value);
        // The list debounces the search into the URL; wait for the query to
        // settle before acting on the single filtered card.
        await Expect(page).ToHaveURLAsync(E2ERegularExpressions.SearchQueryPrefix());
    }

    public async Task CreateAsync(
        string name,
        string city,
        string address,
        string latitude,
        string longitude,
        string? gmapsUrl = null)
    {
        await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Tambah Cabang" }).ClickAsync();
        var dialog = page.GetByRole(AriaRole.Dialog);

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
        await page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Ubah Data" }).ClickAsync();

        var dialog = page.GetByRole(AriaRole.Dialog);
        await dialog.Locator("#edit-office-status").ClickAsync();
        await page.GetByRole(AriaRole.Option, new PageGetByRoleOptions { Name = statusLabel, Exact = true }).ClickAsync();
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Simpan Perubahan" }).ClickAsync();
    }

    public async Task DeleteAsync(string name)
    {
        await OpenActionsAsync(name);
        await page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Hapus Cabang" }).ClickAsync();

        var dialog = page.GetByRole(AriaRole.Alertdialog);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Hapus Cabang", Exact = true }).ClickAsync();
    }

    public Task UndoDeleteAsync() =>
        page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Urungkan" }).ClickAsync();

    private async Task OpenActionsAsync(string name)
    {
        // Callers filter by the unique office name first, so the page has one
        // card and one action button. Waiting for both avoids clicking a stale
        // row while the debounced search is still re-rendering the list.
        await Expect(CardByName(name)).ToBeVisibleAsync();
        var actions = page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Menu Aksi" });
        await Expect(actions).ToHaveCountAsync(1);
        await actions.ClickAsync();
        await Expect(page.GetByRole(AriaRole.Menuitem).First).ToBeVisibleAsync();
    }
}
