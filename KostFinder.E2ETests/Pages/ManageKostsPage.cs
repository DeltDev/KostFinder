using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class ManageKostsPage(IPage page, string baseUrl)
{
    private readonly IPage _page = page;
    private readonly string _baseUrl = baseUrl;

    public ILocator SearchBox => _page.GetByPlaceholder("Cari properti berdasarkan nama, alamat, atau pemilik...");

    public ILocator CreateButton => _page.GetByRole(AriaRole.Button, new() { Name = "Tambah Kost Baru" });

    public Task OpenAsync() => _page.GotoAsync(_baseUrl.TrimEnd('/') + "/manage/kosts");

    public ILocator RowByName(string name) =>
        _page.GetByRole(AriaRole.Row).Filter(new() { HasText = name });

    public async Task ChangeStatusAsync(string name, string statusLabel)
    {
        await OpenActionsAsync(name);
        await _page.GetByRole(AriaRole.Menuitem, new() { Name = "Ubah Status" }).ClickAsync();

        var dialog = _page.GetByRole(AriaRole.Alertdialog);
        await dialog.GetByRole(AriaRole.Combobox).ClickAsync();
        await _page.GetByRole(AriaRole.Option, new() { Name = statusLabel, Exact = true }).ClickAsync();
        await dialog.GetByRole(AriaRole.Button, new() { Name = "Simpan Status" }).ClickAsync();
    }

    public async Task DeleteAsync(string name)
    {
        await OpenActionsAsync(name);
        await _page.GetByRole(AriaRole.Menuitem, new() { Name = "Hapus Kost" }).ClickAsync();

        var dialog = _page.GetByRole(AriaRole.Alertdialog);
        await dialog.GetByRole(AriaRole.Button, new() { Name = "Hapus Kost" }).ClickAsync();
    }

    public async Task OpenActionsAsync(string name)
    {
        await RowByName(name).GetByRole(AriaRole.Button, new() { Name = "Menu Aksi" }).ClickAsync();
    }

    public async Task OpenEditAsync(string name)
    {
        await OpenActionsAsync(name);
        await _page.GetByRole(AriaRole.Menuitem, new() { Name = "Ubah Informasi" }).ClickAsync();
    }

    public async Task OpenRoomsAsync(string name)
    {
        await OpenActionsAsync(name);
        await _page.GetByRole(AriaRole.Menuitem, new() { Name = "Kelola Ruangan" }).ClickAsync();
    }
}
