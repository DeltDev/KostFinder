using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Pages;

public sealed class MyReviewsPage(IPage page, string baseUrl)
{
    public ILocator Heading => page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
    {
        Name = "Review Saya",
        Exact = true
    });

    private ILocator SearchBox => page.GetByPlaceholder("Cari ulasan atau nama kost...");

    private ILocator RatingSelect => page.GetByRole(AriaRole.Combobox).First;

    public Task OpenAsync() => page.GotoAsync(baseUrl.TrimEnd('/') + "/my-reviews");

    public ILocator CardByComment(string comment) =>
        page.GetByText(comment, new PageGetByTextOptions { Exact = false });

    public ILocator KostLink(string name) =>
        page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = name, Exact = true });

    public async Task SearchAsync(string value)
    {
        await SearchBox.FillAsync(value);
        await Expect(SearchBox).ToHaveValueAsync(value);
    }

    public Task ClearSearchAsync() =>
        page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Clear search" }).ClickAsync();

    public async Task FilterRatingAsync(string label)
    {
        await RatingSelect.ClickAsync();
        await page.GetByRole(AriaRole.Option, new PageGetByRoleOptions { Name = label, Exact = true }).ClickAsync();
    }

    public Task EditAsync() =>
        page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Edit Ulasan" }).ClickAsync();

    public async Task DeleteAsync()
    {
        await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Hapus Ulasan" }).ClickAsync();
        var dialog = page.GetByRole(AriaRole.Alertdialog);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions
        {
            Name = "Hapus Ulasan",
            Exact = true
        }).ClickAsync();
    }

    public async Task OpenFirstPhotoAsync()
    {
        var photo = page.GetByRole(AriaRole.Button, new PageGetByRoleOptions
        {
            Name = "Perbesar foto ulasan 1"
        });
        await Expect(photo).ToBeVisibleAsync();
        await photo.ClickAsync();
    }
}
