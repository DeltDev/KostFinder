using Microsoft.Playwright;

namespace KostFinder.E2ETests.Components;

public sealed class KostFilterDialog(IPage page)
{
    private readonly IPage _page = page;

    private ILocator Dialog => _page.GetByRole(AriaRole.Dialog);

    public async Task SelectTypeAsync(string typeLabel)
    {
        await Dialog.GetByLabel("Tipe Penghuni", new LocatorGetByLabelOptions { Exact = true }).ClickAsync();
        await SelectOptionAsync(typeLabel);
    }

    public async Task SelectDistanceAsync(string optionLabel)
    {
        // SelectTrigger id is used because its label contains a dynamic office name.
        await Dialog.Locator("#filter-max-distance").ClickAsync();
        await SelectOptionAsync(optionLabel);
    }

    public async Task SelectPriceAsync(string optionLabel)
    {
        await Dialog.Locator("#filter-max-price").ClickAsync();
        await SelectOptionAsync(optionLabel);
    }

    public async Task CheckOnlyAvailableAsync()
    {
        // The visible base-ui checkbox is the only role=checkbox in this dialog;
        // the hidden native input shares the same label and causes strict-mode conflicts.
        await Dialog.GetByRole(AriaRole.Checkbox).CheckAsync();
    }

    public async Task ToggleFacilityAsync(string facilityName)
    {
        await Dialog.GetByText(facilityName, new LocatorGetByTextOptions { Exact = true }).ClickAsync();
    }

    public async Task SelectCustomPriceAsync(string value)
    {
        await Dialog.Locator("#filter-max-price").ClickAsync();
        await _page.GetByRole(AriaRole.Option, new PageGetByRoleOptions { Name = "Kustom", Exact = true }).ClickAsync();
        await Dialog.Locator("#filter-custom-price-input").FillAsync(value);
    }

    public async Task SelectCustomDistanceAsync(string value)
    {
        await Dialog.Locator("#filter-max-distance").ClickAsync();
        await _page.GetByRole(AriaRole.Option, new PageGetByRoleOptions { Name = "Kustom", Exact = true }).ClickAsync();
        await Dialog.Locator("#filter-custom-distance-input").FillAsync(value);
    }

    public Task ApplyAsync() =>
        Dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Terapkan Filter" }).ClickAsync();

    public Task ResetAsync() =>
        Dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Reset" }).ClickAsync();

    private async Task SelectOptionAsync(string label)
    {
        // SelectContent is rendered in a portal outside the dialog DOM.
        await _page.GetByRole(AriaRole.Option, new PageGetByRoleOptions { Name = label }).ClickAsync();
    }
}
