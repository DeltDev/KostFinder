using Microsoft.Playwright;

namespace KostFinder.E2ETests.Components;

public sealed class KostGallery(IPage page)
{
    private readonly IPage _page = page;

    // The lightbox dialog is named after the kost; identify it by its close button.
    public ILocator Dialog => _page.GetByRole(AriaRole.Dialog).Filter(new LocatorFilterOptions
    {
        Has = _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Tutup galeri" })
    });

    public Task OpenAsync(int index, int total) =>
        _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions
        {
            Name = $"Lihat foto {index} dari {total}"
        }).ClickAsync();

    public Task OpenAllAsync(int count) =>
        _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions
        {
            Name = $"Lihat semua {count} foto"
        }).ClickAsync();

    public Task NextAsync() => Dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Next slide" }).ClickAsync();

    public Task PreviousAsync() => Dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Previous slide" }).ClickAsync();

    public Task SelectThumbnailAsync(int index, string caption) =>
        Dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions
        {
            Name = $"Foto {index}: {caption}",
            Exact = true
        }).ClickAsync();

    /// <summary>Asserts the caption shown in the lightbox footer for the active photo.</summary>
    public Task ActiveCaptionAsync(string caption) =>
        Assertions.Expect(Dialog.GetByRole(AriaRole.Contentinfo).GetByText(caption, new LocatorGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

    public Task CloseAsync()
    {
        // Dispatch a DOM click without pointer events: a real click can fall through
        // to the underlying photo tile after the dialog unmounts and reopen it.
        return Dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Tutup galeri" })
            .DispatchEventAsync("click");
    }
}
