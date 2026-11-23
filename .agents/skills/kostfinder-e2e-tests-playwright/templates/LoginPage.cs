using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class LoginPage
{
    private readonly IPage _page;

    public LoginPage(IPage page) => _page = page;

    private ILocator EmailInput => _page.GetByLabel("Email");
    private ILocator PasswordInput => _page.GetByLabel("Password");
    private ILocator SubmitButton =>
        _page.GetByRole(AriaRole.Button, new() { Name = "Sign in" });

    public Task OpenAsync(string baseUrl) =>
        _page.GotoAsync($"{baseUrl.TrimEnd('/')}/auth/login");

    public async Task SubmitCredentialsAsync(string email, string password)
    {
        await EmailInput.FillAsync(email);
        await PasswordInput.FillAsync(password);
        await SubmitButton.ClickAsync();
    }
}
