using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class ManageKostsPage(IPage page, string baseUrl)
{
    public ILocator SearchBox => page.GetByPlaceholder("Cari properti berdasarkan nama, alamat, atau pemilik...");

    public ILocator CreateButton => page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Tambah Kost Baru" });

    public Task OpenAsync() => page.GotoAsync(baseUrl.TrimEnd('/') + "/manage/kosts");

    public async Task SearchAsync(string value)
    {
        await SearchBox.FillAsync(value);
        await Assertions.Expect(page).ToHaveURLAsync(
            new System.Text.RegularExpressions.Regex(@"[?&]search=[^&]+"));
    }

    public ILocator RowByName(string name) =>
        page.GetByRole(AriaRole.Row).Filter(new LocatorFilterOptions { HasText = name });

    public async Task ChangeStatusAsync(string name, string statusLabel)
    {
        await OpenActionsAsync(name);
        await page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Ubah Status" }).ClickAsync();

        var dialog = page.GetByRole(AriaRole.Alertdialog);
        await dialog.GetByRole(AriaRole.Combobox).ClickAsync();
        await page.GetByRole(AriaRole.Option, new PageGetByRoleOptions { Name = statusLabel, Exact = true }).ClickAsync();
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Simpan Status" }).ClickAsync();
    }

    public async Task DeleteAsync(string name)
    {
        await OpenActionsAsync(name);
        await page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Hapus Kost" }).ClickAsync();

        var dialog = page.GetByRole(AriaRole.Alertdialog);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Hapus Kost" }).ClickAsync();
    }

    public async Task AssignOwnerAsync(string name, string ownerOption)
    {
        await OpenActionsAsync(name);
        var assignItem = page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions
        {
            Name = "Tautkan Pemilik",
            Exact = true
        });
        if (await assignItem.CountAsync() == 0)
        {
            await page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Ganti Pemilik", Exact = true }).ClickAsync();
        }
        else
        {
            await assignItem.ClickAsync();
        }

        var dialog = page.GetByRole(AriaRole.Dialog);
        // Options render as "Full Name (email)"; filter by the email fragment.
        await dialog.Locator("#assign-owner-combobox").FillAsync(ownerOption);
        await page.GetByRole(AriaRole.Option)
            .Filter(new LocatorFilterOptions { HasText = ownerOption })
            .ClickAsync();
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Simpan Delegasi" }).ClickAsync();
    }

    public async Task OpenActionsAsync(string name)
    {
        await RowByName(name).GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Menu Aksi" }).ClickAsync();
    }

    public async Task OpenEditAsync(string name)
    {
        await OpenActionsAsync(name);
        await page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Ubah Informasi" }).ClickAsync();
    }

    public async Task OpenRoomsAsync(string name)
    {
        await OpenActionsAsync(name);
        await page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Kelola Ruangan" }).ClickAsync();
    }
}
