using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class DashboardPage(IPage page, string baseUrl)
{
    public Task OpenAsync() => page.GotoAsync(baseUrl.TrimEnd('/') + "/dashboard");

    public ILocator Kpi(string label) =>
        page.GetByText(label, new PageGetByTextOptions { Exact = true });

    // The admin label also appears in a chart legend; the header badge is first.
    public ILocator RoleBadge(string label) =>
        page.GetByRole(AriaRole.Main).GetByText(label, new LocatorGetByTextOptions { Exact = true }).First;

    // Quick-action links include their description in the accessible name;
    // sidebar links expose only the short label, hence the anchored regex.
    public ILocator QuickAction(string label) =>
        page.GetByRole(AriaRole.Main).GetByRole(AriaRole.Link, new LocatorGetByRoleOptions
        {
            NameRegex = new Regex("^" + Regex.Escape(label) + @"\s")
        });

    public ILocator SectionTitle(string label) =>
        page.GetByText(label, new PageGetByTextOptions { Exact = true });
}
