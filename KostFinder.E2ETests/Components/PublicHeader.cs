using Microsoft.Playwright;

namespace KostFinder.E2ETests.Components;

public sealed class PublicHeader(IPage page)
{
    // Rendered as Button with a Link child; its accessible role varies by base-ui version.
    public ILocator LoginButton => page.GetByText("Masuk Akun", new PageGetByTextOptions { Exact = true });

    public ILocator AccountMenu => page.GetByLabel("Menu akun");

    public async Task LogoutAsync()
    {
        await AccountMenu.ClickAsync();
        await page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Keluar" }).ClickAsync();

        var dialog = page.GetByRole(AriaRole.Alertdialog);
        await dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Keluar" }).ClickAsync();
    }
}
