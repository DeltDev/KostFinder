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
        await _page.GetByLabel("Nama Tipe Kamar", new PageGetByLabelOptions { Exact = true }).FillAsync(name);
        await _page.GetByLabel("Tarif Sewa Per Bulan (Rp)", new PageGetByLabelOptions { Exact = true }).FillAsync(price);
        await _page.GetByLabel("Jumlah Kamar Tersedia (Siap Huni)", new PageGetByLabelOptions { Exact = true }).FillAsync(availableRooms);
        await _page.GetByLabel("Panjang Kamar (meter)", new PageGetByLabelOptions { Exact = true }).FillAsync(length);
        await _page.GetByLabel("Lebar Kamar (meter)", new PageGetByLabelOptions { Exact = true }).FillAsync(width);
    }

    public async Task FillAllFieldsAsync(
        string name,
        string price,
        string availableRooms,
        string length,
        string width,
        string description)
    {
        await FillAsync(name, price, availableRooms, length, width);
        await _page.GetByLabel("Deskripsi & Keunggulan Kamar (Opsional)", new PageGetByLabelOptions { Exact = true })
            .FillAsync(description);
    }

    public Task ToggleFacilityAsync(string facilityName)
    {
        // Facility checkbox has no accessible name; its adjacent text is the label.
        return _page.GetByText(facilityName, new PageGetByTextOptions { Exact = true }).ClickAsync();
    }

    public Task UploadImageAsync(string path) => UploadImagesAsync(path);

    public async Task UploadImagesAsync(params string[] paths)
    {
        // Hidden file input has no accessible attributes; multiple files in one selection.
        await _page.Locator("input[type=file]").SetInputFilesAsync(paths);
        await _page.GetByText("Foto Berhasil Ditambahkan", new PageGetByTextOptions { Exact = true }).WaitForAsync();
    }

    public Task SetCaptionAsync(int index, string caption) =>
        _page.GetByLabel($"Keterangan / Caption Foto #{index + 1}", new PageGetByLabelOptions { Exact = true })
            .FillAsync(caption);

    public async Task SetCoverAsync(int index)
    {
        // Only non-cover photos expose this button; index is intentionally ignored.
        _ = index;
        await _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Jadikan Foto Utama" }).First.ClickAsync();
    }

    public async Task RemovePhotoAsync(int index)
    {
        // Room gallery removes immediately (no confirmation dialog, unlike kost form).
        await _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Hapus" }).Nth(index).ClickAsync();
    }

    public Task SubmitCreateAsync() =>
        _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Daftarkan Tipe Kamar" }).ClickAsync();

    public Task SubmitEditAsync() =>
        _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Simpan Perubahan Kamar" }).ClickAsync();
}
