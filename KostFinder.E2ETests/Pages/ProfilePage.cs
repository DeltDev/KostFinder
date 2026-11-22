using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class ProfilePage(IPage page, string baseUrl)
{
    public ILocator FullNameLabel => page.GetByText("Nama Lengkap", new PageGetByTextOptions { Exact = true });

    public Task OpenAsync() => page.GotoAsync(baseUrl.TrimEnd('/') + "/profile");

    public Task ClickChangeNameAsync() =>
        page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Ubah Nama" }).ClickAsync();

    public async Task ChangeNameAsync(string newName)
    {
        await ClickChangeNameAsync();
        var dialog = page.GetByRole(AriaRole.Dialog);
        await dialog.GetByLabel("Nama Lengkap", new LocatorGetByLabelOptions { Exact = true }).FillAsync(newName);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Simpan Nama" }).ClickAsync();
    }

    public async Task ChangePasswordAsync(string current, string newPassword)
    {
        await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Ubah Password" }).ClickAsync();
        var dialog = page.GetByRole(AriaRole.Dialog);
        await dialog.GetByLabel("Password Saat Ini", new LocatorGetByLabelOptions { Exact = true }).FillAsync(current);
        await dialog.GetByLabel("Password Baru", new LocatorGetByLabelOptions { Exact = true }).FillAsync(newPassword);
        await dialog.GetByLabel("Konfirmasi Password Baru", new LocatorGetByLabelOptions { Exact = true }).FillAsync(newPassword);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Ubah Password" }).ClickAsync();
    }
}
