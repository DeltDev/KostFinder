using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class DashboardPage(IPage page, string baseUrl)
{
    private readonly IPage _page = page;
    private readonly string _baseUrl = baseUrl;

    public Task OpenAsync() => _page.GotoAsync(_baseUrl.TrimEnd('/') + "/dashboard");

    public ILocator Kpi(string label) =>
        _page.GetByText(label, new PageGetByTextOptions { Exact = true });

    // The admin label also appears in a chart legend; the header badge is first.
    public ILocator RoleBadge(string label) =>
        _page.GetByRole(AriaRole.Main).GetByText(label, new LocatorGetByTextOptions { Exact = true }).First;

    // Quick-action links include their description in the accessible name;
    // sidebar links expose only the short label, hence the anchored regex.
    public ILocator QuickAction(string label) =>
        _page.GetByRole(AriaRole.Main).GetByRole(AriaRole.Link, new LocatorGetByRoleOptions
        {
            NameRegex = new Regex("^" + Regex.Escape(label) + @"\s")
        });

    public ILocator SectionTitle(string label) =>
        _page.GetByText(label, new PageGetByTextOptions { Exact = true });
}
