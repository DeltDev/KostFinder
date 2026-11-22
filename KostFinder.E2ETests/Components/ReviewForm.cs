using Microsoft.Playwright;

namespace KostFinder.E2ETests.Components;

public sealed class ReviewForm(IPage page)
{
    private readonly IPage _page = page;

    private ILocator Dialog => _page.GetByRole(AriaRole.Dialog);

    public Task OpenCreateAsync() =>
        _page.GetByRole(AriaRole.Button, new() { Name = "Tulis Ulasan" }).ClickAsync();

    public Task OpenEditAsync() =>
        _page.GetByRole(AriaRole.Button, new() { Name = "Edit Ulasan" }).First.ClickAsync();

    public Task SetRatingAsync(string label, int stars) =>
        Dialog.GetByRole(AriaRole.Button, new() { Name = $"{label} {stars} bintang", Exact = true }).ClickAsync();

    public Task FillCommentAsync(string comment) =>
        Dialog.GetByLabel("Ulasan Anda", new() { Exact = true }).FillAsync(comment);

    public async Task UploadPhotosAsync(params string[] paths)
    {
        await Dialog.Locator("input[type=file]").SetInputFilesAsync(paths);
        await _page.GetByText("Foto Berhasil Diunggah", new() { Exact = true }).WaitForAsync();
    }

    public Task SetCaptionAsync(int index, string caption) =>
        Dialog.GetByPlaceholder("Keterangan foto (wajib)").Nth(index).FillAsync(caption);

    public Task RemovePhotoAsync(int index) =>
        Dialog.GetByRole(AriaRole.Button, new() { Name = $"Hapus foto {index}" }).ClickAsync();

    public Task SubmitCreateAsync() =>
        Dialog.GetByRole(AriaRole.Button, new() { Name = "Kirim Ulasan", Exact = true }).ClickAsync();

    public Task SubmitEditAsync() =>
        Dialog.GetByRole(AriaRole.Button, new() { Name = "Simpan Perubahan", Exact = true }).ClickAsync();
}
