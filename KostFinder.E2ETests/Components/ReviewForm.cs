using Microsoft.Playwright;

namespace KostFinder.E2ETests.Components;

public sealed class ReviewForm(IPage page)
{
    public Task OpenCreateAsync() =>
        page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Tulis Ulasan" }).ClickAsync();

    public Task OpenEditAsync() =>
        page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Edit Ulasan" }).First.ClickAsync();

    public Task SetRatingAsync(string label, int stars) =>
        page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = $"{label} {stars} bintang", Exact = true }).ClickAsync();

    public Task FillCommentAsync(string comment) =>
        page.Locator("#review-comment-input").FillAsync(comment);

    public async Task UploadPhotosAsync(params string[] paths)
    {
        await page.Locator("input[type=file]").SetInputFilesAsync(paths);
        await page.GetByText("Foto Berhasil Diunggah", new PageGetByTextOptions { Exact = true }).WaitForAsync();
    }

    public Task SetCaptionAsync(int index, string caption) =>
        page.GetByPlaceholder("Keterangan foto (wajib)").Nth(index).FillAsync(caption);

    public Task RemovePhotoAsync(int index) =>
        page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = $"Hapus foto {index}" }).ClickAsync();

    public Task SubmitCreateAsync() =>
        page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Kirim Ulasan", Exact = true }).ClickAsync();

    public Task SubmitEditAsync() =>
        page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Simpan Perubahan", Exact = true }).ClickAsync();
}
