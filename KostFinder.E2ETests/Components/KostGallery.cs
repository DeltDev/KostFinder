using Microsoft.Playwright;

namespace KostFinder.E2ETests.Components;

public sealed class KostGallery(IPage page)
{
    private readonly IPage _page = page;

    // The lightbox dialog is named after the kost; identify it by its close button.
    public ILocator Dialog => _page.GetByRole(AriaRole.Dialog).Filter(new()
    {
        Has = _page.GetByRole(AriaRole.Button, new() { Name = "Tutup galeri" })
    });

    public Task OpenAsync(int index, int total) =>
        _page.GetByRole(AriaRole.Button, new()
        {
            Name = $"Lihat foto {index} dari {total}"
        }).ClickAsync();

    public Task OpenAllAsync(int count) =>
        _page.GetByRole(AriaRole.Button, new()
        {
            Name = $"Lihat semua {count} foto"
        }).ClickAsync();

    public Task NextAsync() => Dialog.GetByRole(AriaRole.Button, new() { Name = "Next slide" }).ClickAsync();

    public Task PreviousAsync() => Dialog.GetByRole(AriaRole.Button, new() { Name = "Previous slide" }).ClickAsync();

    public Task SelectThumbnailAsync(int index, string caption) =>
        Dialog.GetByRole(AriaRole.Button, new()
        {
            Name = $"Foto {index}: {caption}",
            Exact = true
        }).ClickAsync();

    /// <summary>Asserts the caption shown in the lightbox footer for the active photo.</summary>
    public Task ActiveCaptionAsync(string caption) =>
        Assertions.Expect(Dialog.GetByRole(AriaRole.Contentinfo).GetByText(caption, new() { Exact = true }))
            .ToBeVisibleAsync();

    public Task CloseAsync()
    {
        // Dispatch a DOM click without pointer events: a real click can fall through
        // to the underlying photo tile after the dialog unmounts and reopen it.
        return Dialog.GetByRole(AriaRole.Button, new() { Name = "Tutup galeri" })
            .DispatchEventAsync("click");
    }
}
