using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class AdminUsersPage(IPage page, string baseUrl)
{
    private readonly IPage _page = page;
    private readonly string _baseUrl = baseUrl;

    public ILocator SearchBox => _page.GetByPlaceholder("Cari nama atau email pengguna...");

    public ILocator CreateButton => _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Tambah Pengguna" });

    public Task OpenAsync() => _page.GotoAsync(_baseUrl.TrimEnd('/') + "/admin/users");

    public ILocator RowByEmail(string email) =>
        _page.GetByRole(AriaRole.Row).Filter(new LocatorFilterOptions { HasText = email });

    /// <summary>
    /// Fills search and waits for the debounced router update. Opening a row menu
    /// before the URL settles lets the table re-render and close the dropdown.
    /// </summary>
    public async Task SearchAsync(string value)
    {
        await SearchBox.FillAsync(value);
        await Assertions.Expect(_page).ToHaveURLAsync(
            new System.Text.RegularExpressions.Regex(@"[?&]search=[^&]+"));
    }

    public async Task CreateUserAsync(string fullName, string email, string password, string roleLabel)
    {
        await CreateButton.ClickAsync();
        var dialog = _page.GetByRole(AriaRole.Dialog);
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
        await _page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Ubah Role" }).ClickAsync();

        var dialog = _page.GetByRole(AriaRole.Dialog);
        await SelectRoleAsync(dialog, newRoleLabel);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Simpan Perubahan" }).ClickAsync();
    }

    public async Task EditUserProfileAsync(string email, string fullName, string newEmail)
    {
        await OpenActionsAsync(RowByEmail(email));
        await _page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Ubah Profil" }).ClickAsync();

        var dialog = _page.GetByRole(AriaRole.Dialog);
        await dialog.GetByLabel("Nama Lengkap", new LocatorGetByLabelOptions { Exact = true }).FillAsync(fullName);
        await dialog.GetByLabel("Email", new LocatorGetByLabelOptions { Exact = true }).FillAsync(newEmail);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Simpan Perubahan" }).ClickAsync();
    }

    public async Task DeleteUserAsync(string email)
    {
        await OpenActionsAsync(RowByEmail(email));
        await _page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Hapus Pengguna" }).ClickAsync();

        var dialog = _page.GetByRole(AriaRole.Alertdialog);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Hapus Pengguna" }).ClickAsync();
    }

    public async Task OpenActionsAsync(ILocator row)
    {
        await row.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Menu Aksi" }).ClickAsync();
    }

    private async Task SelectRoleAsync(ILocator dialog, string roleLabel)
    {
        await dialog.GetByRole(AriaRole.Combobox).ClickAsync();
        // SelectContent is rendered in a portal outside the dialog DOM.
        await _page.GetByRole(AriaRole.Option, new PageGetByRoleOptions { Name = roleLabel, Exact = true }).ClickAsync();
    }
}
