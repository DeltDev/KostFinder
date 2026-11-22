using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class LoginPage(IPage page, string baseUrl)
{
    private ILocator EmailField => page.GetByLabel("Email");
    private ILocator PasswordField => page.GetByLabel("Password", new PageGetByLabelOptions { Exact = true });

    public Task OpenAsync() => page.GotoAsync(baseUrl.TrimEnd('/') + "/auth/login");

    public Task FillEmailAsync(string email) => EmailField.FillAsync(email);

    public Task FillPasswordAsync(string password) => PasswordField.FillAsync(password);

    public Task SubmitAsync() =>
        page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Masuk" }).ClickAsync();
}
