using Microsoft.Playwright;

namespace KostFinder.E2ETests.Components;

public sealed class KostSortDialog(IPage page)
{
    private readonly IPage _page = page;

    private ILocator Dialog => _page.GetByRole(AriaRole.Dialog);

    public Task SelectAsync(string optionName) =>
        Dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = optionName }).ClickAsync();

    public Task ApplyAsync() =>
        Dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Terapkan" }).ClickAsync();
}
