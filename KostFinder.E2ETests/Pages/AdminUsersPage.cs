using KostFinder.E2ETests.Utilities;
using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class AdminUsersPage(IPage page, string baseUrl)
{
    private ILocator SearchBox => page.GetByPlaceholder("Cari nama atau email pengguna...");

    private ILocator CreateButton => page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Tambah Pengguna" });

    public Task OpenAsync() => page.GotoAsync(baseUrl.TrimEnd('/') + "/admin/users");

    public ILocator RowByEmail(string email) =>
        page.GetByRole(AriaRole.Row).Filter(new LocatorFilterOptions { HasText = email });

    /// <summary>
    /// Fills search and waits for the debounced router update. Opening a row menu
    /// before the URL settles lets the table re-render and close the dropdown.
    /// </summary>
    public async Task SearchAsync(string value)
    {
        await SearchBox.FillAsync(value);
        await Assertions.Expect(page).ToHaveURLAsync(
            E2ERegularExpressions.SearchQuery());
    }

    public async Task CreateUserAsync(string fullName, string email, string password, string roleLabel)
    {
        await CreateButton.ClickAsync();
        var dialog = page.GetByRole(AriaRole.Dialog);
        await dialog.GetByLabel("Nama Lengkap", new LocatorGetByLabelOptions { Exact = true }).FillAsync(fullName);
        await dialog.GetByLabel("Email", new LocatorGetByLabelOptions { Exact = true }).FillAsync(email);
        await dialog.GetByLabel("Password", new LocatorGetByLabelOptions { Exact = true }).FillAsync(password);
        await SelectRoleAsync(dialog, roleLabel);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Simpan" }).ClickAsync();
    }

    public async Task ChangeRoleAsync(string email, string newRoleLabel)
    {
        var row = RowByEmail(email);
        await OpenActionsAsync(row);
        await page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Ubah Role" }).ClickAsync();

        var dialog = page.GetByRole(AriaRole.Dialog);
        await SelectRoleAsync(dialog, newRoleLabel);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Simpan Perubahan" }).ClickAsync();
    }

    public async Task EditUserProfileAsync(string email, string fullName, string newEmail)
    {
        await OpenActionsAsync(RowByEmail(email));
        await page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Ubah Profil" }).ClickAsync();

        var dialog = page.GetByRole(AriaRole.Dialog);
        await dialog.GetByLabel("Nama Lengkap", new LocatorGetByLabelOptions { Exact = true }).FillAsync(fullName);
        await dialog.GetByLabel("Email", new LocatorGetByLabelOptions { Exact = true }).FillAsync(newEmail);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Simpan Perubahan" }).ClickAsync();
    }

    public async Task DeleteUserAsync(string email)
    {
        await OpenActionsAsync(RowByEmail(email));
        await page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Hapus Pengguna" }).ClickAsync();

        var dialog = page.GetByRole(AriaRole.Alertdialog);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Hapus Pengguna" }).ClickAsync();
    }

    public static async Task OpenActionsAsync(ILocator row)
    {
        await row.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Menu Aksi" }).ClickAsync();
    }

    private async Task SelectRoleAsync(ILocator dialog, string roleLabel)
    {
        await dialog.GetByRole(AriaRole.Combobox).ClickAsync();
        // SelectContent is rendered in a portal outside the dialog DOM.
        await page.GetByRole(AriaRole.Option, new PageGetByRoleOptions { Name = roleLabel, Exact = true }).ClickAsync();
    }
}
