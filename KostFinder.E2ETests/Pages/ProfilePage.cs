using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class ProfilePage(IPage page, string baseUrl)
{
    private readonly IPage _page = page;
    private readonly string _baseUrl = baseUrl;

    public ILocator FullNameLabel => _page.GetByText("Nama Lengkap", new() { Exact = true });

    public Task OpenAsync() => _page.GotoAsync(_baseUrl.TrimEnd('/') + "/profile");

    public Task ClickChangeNameAsync() =>
        _page.GetByRole(AriaRole.Button, new() { Name = "Ubah Nama" }).ClickAsync();

    public async Task ChangeNameAsync(string newName)
    {
        await ClickChangeNameAsync();
        var dialog = _page.GetByRole(AriaRole.Dialog);
        await dialog.GetByLabel("Nama Lengkap", new() { Exact = true }).FillAsync(newName);
        await dialog.GetByRole(AriaRole.Button, new() { Name = "Simpan Nama" }).ClickAsync();
    }

    public async Task ChangePasswordAsync(string current, string newPassword)
    {
        await _page.GetByRole(AriaRole.Button, new() { Name = "Ubah Password" }).ClickAsync();
        var dialog = _page.GetByRole(AriaRole.Dialog);
        await dialog.GetByLabel("Password Saat Ini", new() { Exact = true }).FillAsync(current);
        await dialog.GetByLabel("Password Baru", new() { Exact = true }).FillAsync(newPassword);
        await dialog.GetByLabel("Konfirmasi Password Baru", new() { Exact = true }).FillAsync(newPassword);
        await dialog.GetByRole(AriaRole.Button, new() { Name = "Ubah Password" }).ClickAsync();
    }
}
