using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class KostFormPage(IPage page, string baseUrl)
{
    private readonly IPage _page = page;
    private readonly string _baseUrl = baseUrl;

    public Task OpenCreateAsync() => _page.GotoAsync(_baseUrl.TrimEnd('/') + "/manage/kosts/create");

    public Task OpenEditAsync(Guid kostId) =>
        _page.GotoAsync(_baseUrl.TrimEnd('/') + "/manage/kosts/" + kostId + "/edit");

    public async Task FillAsync(string name, string typeLabel, string description, string address, string phone)
    {
        await _page.GetByLabel("Nama Kost").FillAsync(name);
        await _page.GetByLabel("Tipe Penghuni Kost").ClickAsync();
        await _page.GetByRole(AriaRole.Option, new() { Name = typeLabel, Exact = true }).ClickAsync();
        await _page.GetByLabel("Deskripsi Kost & Lingkungan").FillAsync(description);
        await _page.GetByLabel("Alamat Lengkap").FillAsync(address);
        await _page.GetByLabel("Latitude").FillAsync("-7.35");
        await _page.GetByLabel("Longitude").FillAsync("110.51");
        await _page.GetByLabel("Nama Kontak Pengelola").FillAsync("E2E Contact");
        await _page.GetByLabel("Nomor WhatsApp / Kontak Aktif").FillAsync(phone);
    }

    public async Task UploadImageAsync(string path)
    {
        // The gallery input is hidden and deliberately has no accessible attributes.
        await _page.Locator("input[type=file]").SetInputFilesAsync(path);
    }

    public Task SubmitCreateAsync() =>
        _page.GetByRole(AriaRole.Button, new() { Name = "Simpan Sebagai Draf" }).ClickAsync();

    public Task SubmitEditAsync() =>
        _page.GetByRole(AriaRole.Button, new() { Name = "Simpan Perubahan Kost" }).ClickAsync();
}
