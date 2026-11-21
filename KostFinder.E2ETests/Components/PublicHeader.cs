using Microsoft.Playwright;

namespace KostFinder.E2ETests.Components;

public sealed class PublicHeader(IPage page)
{
    private readonly IPage _page = page;

    // Rendered as Button with a Link child; its accessible role varies by base-ui version.
    public ILocator LoginButton => _page.GetByText("Masuk Akun", new() { Exact = true });

    public ILocator AccountMenu => _page.GetByLabel("Menu akun");

    public async Task LogoutAsync()
    {
        await AccountMenu.ClickAsync();
        await _page.GetByRole(AriaRole.Menuitem, new() { Name = "Keluar" }).ClickAsync();

        var dialog = _page.GetByRole(AriaRole.Alertdialog);
        await dialog.GetByRole(AriaRole.Button, new() { Name = "Keluar" }).ClickAsync();
    }
}
