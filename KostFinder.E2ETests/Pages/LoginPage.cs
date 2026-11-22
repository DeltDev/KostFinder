using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class LoginPage(IPage page, string baseUrl)
{
    private readonly IPage _page = page;
    private readonly string _baseUrl = baseUrl;

    public ILocator EmailField => _page.GetByLabel("Email");
    public ILocator PasswordField => _page.GetByLabel("Password", new PageGetByLabelOptions { Exact = true });

    public Task OpenAsync() => _page.GotoAsync(_baseUrl.TrimEnd('/') + "/auth/login");

    public Task FillEmailAsync(string email) => EmailField.FillAsync(email);

    public Task FillPasswordAsync(string password) => PasswordField.FillAsync(password);

    public Task SubmitAsync() =>
        _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Masuk" }).ClickAsync();
}
