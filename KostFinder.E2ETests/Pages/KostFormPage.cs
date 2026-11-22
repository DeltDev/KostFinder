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
        await _page.GetByLabel("Nama Kost", new PageGetByLabelOptions { Exact = true }).FillAsync(name);
        await SelectTypeAsync(typeLabel);
        await _page.GetByLabel("Deskripsi Kost & Lingkungan", new PageGetByLabelOptions { Exact = true }).FillAsync(description);
        await _page.GetByLabel("Alamat Lengkap", new PageGetByLabelOptions { Exact = true }).FillAsync(address);
        await _page.GetByLabel("Latitude", new PageGetByLabelOptions { Exact = true }).FillAsync("-7.35");
        await _page.GetByLabel("Longitude", new PageGetByLabelOptions { Exact = true }).FillAsync("110.51");
        await _page.GetByLabel("Nama Kontak Pengelola", new PageGetByLabelOptions { Exact = true }).FillAsync("E2E Contact");
        await _page.GetByLabel("Nomor WhatsApp / Kontak Aktif", new PageGetByLabelOptions { Exact = true }).FillAsync(phone);
    }

    public async Task FillAllFieldsAsync(
        string name,
        string typeLabel,
        string description,
        string address,
        string gmapsUrl,
        string latitude,
        string longitude,
        string contactName,
        string contactNumber)
    {
        await _page.GetByLabel("Nama Kost", new PageGetByLabelOptions { Exact = true }).FillAsync(name);
        await SelectTypeAsync(typeLabel);
        await _page.GetByLabel("Deskripsi Kost & Lingkungan", new PageGetByLabelOptions { Exact = true }).FillAsync(description);
        await _page.GetByLabel("Alamat Lengkap", new PageGetByLabelOptions { Exact = true }).FillAsync(address);
        await _page.GetByLabel("Tautan Google Maps (gmaps_url)", new PageGetByLabelOptions { Exact = true }).FillAsync(gmapsUrl);
        // Fill coordinates after the URL because URL parsing can overwrite them.
        await _page.GetByLabel("Latitude", new PageGetByLabelOptions { Exact = true }).FillAsync(latitude);
        await _page.GetByLabel("Longitude", new PageGetByLabelOptions { Exact = true }).FillAsync(longitude);
        await _page.GetByLabel("Nama Kontak Pengelola", new PageGetByLabelOptions { Exact = true }).FillAsync(contactName);
        await _page.GetByLabel("Nomor WhatsApp / Kontak Aktif", new PageGetByLabelOptions { Exact = true }).FillAsync(contactNumber);
    }

    private async Task SelectTypeAsync(string typeLabel)
    {
        await _page.GetByLabel("Tipe Penghuni Kost", new PageGetByLabelOptions { Exact = true }).ClickAsync();
        await _page.GetByRole(AriaRole.Option, new PageGetByRoleOptions { Name = typeLabel, Exact = true }).ClickAsync();
    }

    public Task ToggleFacilityAsync(string facilityName)
    {
        // The base-ui checkbox has no accessible name; its adjacent text is the label.
        return _page.GetByText(facilityName, new PageGetByTextOptions { Exact = true }).ClickAsync();
    }

    /// <summary>Uploads a file expected to be rejected; no success toast is awaited.</summary>
    public Task UploadInvalidFileAsync(string path) =>
        _page.Locator("input[type=file]").SetInputFilesAsync(path);

    public Task UploadImageAsync(string path) => UploadImagesAsync(path);

    public async Task UploadImagesAsync(params string[] paths)
    {
        // Hidden file input has no accessible attributes; multiple files in one selection.
        await _page.Locator("input[type=file]").SetInputFilesAsync(paths);
        await _page.GetByText("Foto Berhasil Diunggah", new PageGetByTextOptions { Exact = true }).WaitForAsync();
    }

    public Task SetCaptionAsync(int index, string caption) =>
        _page.GetByLabel($"Keterangan / Caption Foto #{index + 1}", new PageGetByLabelOptions { Exact = true })
            .FillAsync(caption);

    /// <summary>index selects one of several identical "Aksi foto" triggers.</summary>
    public async Task SetCoverAsync(int index)
    {
        await _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Aksi foto" }).Nth(index).ClickAsync();
        await _page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Jadikan Cover" }).ClickAsync();
    }

    /// <summary>index selects one of several identical "Aksi foto" triggers.</summary>
    public async Task RemovePhotoAsync(int index)
    {
        await _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Aksi foto" }).Nth(index).ClickAsync();
        await _page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Hapus Foto" }).ClickAsync();

        var dialog = _page.GetByRole(AriaRole.Alertdialog);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Hapus Foto" }).ClickAsync();
    }

    public Task SubmitCreateAsync() =>
        _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Simpan Sebagai Draf" }).ClickAsync();

    public Task SubmitEditAsync() =>
        _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Simpan Perubahan Kost" }).ClickAsync();
}
