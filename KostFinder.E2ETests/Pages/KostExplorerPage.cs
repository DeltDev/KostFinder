using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class KostExplorerPage(IPage page, string baseUrl)
{
    private readonly IPage _page = page;
    private readonly string _baseUrl = baseUrl;

    public ILocator SearchBox => _page.GetByPlaceholder("Cari nama atau alamat kost...");

    public ILocator FilterButton => _page.GetByRole(AriaRole.Button, new() { Name = "Filter Lanjutan" });

    public ILocator SortButton => _page.GetByRole(AriaRole.Button, new() { Name = "Urutkan" });

    public Task OpenAsync() => _page.GotoAsync(_baseUrl.TrimEnd('/') + "/kosts");

    public ILocator KostCardByName(string name) =>
        _page.GetByRole(AriaRole.Heading, new() { Name = name });
}
