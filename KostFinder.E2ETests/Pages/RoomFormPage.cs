using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class RoomFormPage(IPage page, string baseUrl)
{
    private readonly IPage _page = page;
    private readonly string _baseUrl = baseUrl;

    public Task OpenCreateAsync(Guid kostId) =>
        _page.GotoAsync(_baseUrl.TrimEnd('/') + "/manage/kosts/" + kostId + "/rooms/create");

    public Task OpenEditAsync(Guid kostId, Guid roomId) =>
        _page.GotoAsync(_baseUrl.TrimEnd('/') + "/manage/kosts/" + kostId + "/rooms/" + roomId + "/edit");

    public async Task FillAsync(
        string name,
        string price,
        string availableRooms,
        string length = "3.5",
        string width = "3.0")
    {
        await _page.GetByLabel("Nama Tipe Kamar").FillAsync(name);
        await _page.GetByLabel("Tarif Sewa Per Bulan (Rp)").FillAsync(price);
        await _page.GetByLabel("Jumlah Kamar Tersedia (Siap Huni)").FillAsync(availableRooms);
        await _page.GetByLabel("Panjang Kamar (meter)").FillAsync(length);
        await _page.GetByLabel("Lebar Kamar (meter)").FillAsync(width);
    }

    public async Task UploadImageAsync(string path)
    {
        // Hidden file input with no accessible attributes.
        await _page.Locator("input[type=file]").SetInputFilesAsync(path);
    }

    public Task SubmitCreateAsync() =>
        _page.GetByRole(AriaRole.Button, new() { Name = "Daftarkan Tipe Kamar" }).ClickAsync();

    public Task SubmitEditAsync() =>
        _page.GetByRole(AriaRole.Button, new() { Name = "Simpan Perubahan Kamar" }).ClickAsync();
}
