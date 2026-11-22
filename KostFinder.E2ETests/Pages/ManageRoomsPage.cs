using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class ManageRoomsPage(IPage page, string baseUrl)
{
    private readonly IPage _page = page;
    private readonly string _baseUrl = baseUrl;

    public ILocator AddRoomButton =>
        _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Tambah Tipe Kamar", Exact = true });

    public Task OpenAsync(Guid kostId) =>
        _page.GotoAsync(_baseUrl.TrimEnd('/') + "/manage/kosts/" + kostId + "/rooms");

    public ILocator RoomRowByName(string name) =>
        _page.GetByRole(AriaRole.Row).Filter(new LocatorFilterOptions { HasText = name });

    public async Task ChangeAvailabilityAsync(string roomName, int count)
    {
        await OpenActionsAsync(roomName);
        await _page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Ubah Ketersediaan" }).ClickAsync();

        var dialog = _page.GetByRole(AriaRole.Dialog);
        // The number input sits inside an InputGroup, so FormControl's generated id
        // lands on the wrapper, not the input. Locate by role instead of label.
        await dialog.GetByRole(AriaRole.Spinbutton).FillAsync(count.ToString());
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Simpan Perubahan" }).ClickAsync();
    }

    public async Task ChangeAvailabilityWithStepperAsync(string roomName, int increments, bool increase)
    {
        await OpenActionsAsync(roomName);
        await _page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Ubah Ketersediaan" }).ClickAsync();

        var dialog = _page.GetByRole(AriaRole.Dialog);
        var buttonName = increase ? "Tambah 1 unit" : "Kurangi 1 unit";
        for (var i = 0; i < increments; i++)
        {
            await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = buttonName }).ClickAsync();
        }

        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Simpan Perubahan" }).ClickAsync();
    }

    public async Task DeleteRoomAsync(string roomName)
    {
        await OpenActionsAsync(roomName);
        await _page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Hapus Tipe Kamar" }).ClickAsync();

        var dialog = _page.GetByRole(AriaRole.Alertdialog);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Hapus Kamar" }).ClickAsync();
    }

    public async Task OpenEditAsync(string roomName)
    {
        await OpenActionsAsync(roomName);
        await _page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Ubah Tipe Kamar" }).ClickAsync();
    }

    private async Task OpenActionsAsync(string roomName)
    {
        await RoomRowByName(roomName).GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Menu Aksi" }).ClickAsync();
    }
}
