using System.Text.RegularExpressions;
using KostFinder.E2ETests.Models;
using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using KostFinder.E2ETests.Utilities;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Tests;

public class ProfileTests : BaseTest
{
    [Test]
    public async Task Profile_ValidName_UpdatesFullName()
    {
        using var api = await CreateAdminApiAsync();
        var email = TestDataFactory.UniqueEmail("profile.name");
        const string password = "E2EPass123!";
        var userId = await api.CreateUserAsync(email, password, "Original Name", "User");

        try
        {
            await LoginAsAsync(email, password);
            var profile = new ProfilePage(Page, Settings.BaseUrl);
            await profile.OpenAsync();

            var newName = TestDataFactory.UniqueName("Renamed");
            await profile.ChangeNameAsync(newName);

            await Expect(Page.GetByText(newName, new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        }
        finally
        {
            await api.DeleteUserAsync(userId);
        }
    }

    [Test]
    public async Task Profile_PasswordChange_RequiresNewLogin()
    {
        using var api = await CreateAdminApiAsync();
        var email = TestDataFactory.UniqueEmail("profile.password");
        const string oldPassword = "E2EOldPass123!";
        const string newPassword = "E2ENewPass123!";
        var userId = await api.CreateUserAsync(email, oldPassword, "Password Tester", "User");

        try
        {
            await LoginAsAsync(email, oldPassword);
            var profile = new ProfilePage(Page, Settings.BaseUrl);
            await profile.OpenAsync();
            await profile.ChangePasswordAsync(oldPassword, newPassword);

            await Expect(Page).ToHaveURLAsync(new Regex(@"/auth/login/?$"));

            var login = new LoginPage(Page, Settings.BaseUrl);
            await login.FillEmailAsync(email);
            await login.FillPasswordAsync(oldPassword);
            await login.SubmitAsync();
            await Expect(Page.GetByText("Gagal Masuk")).ToBeVisibleAsync();

            await login.FillPasswordAsync(newPassword);
            await login.SubmitAsync();
            await Expect(Page.GetByLabel("Menu akun")).ToBeVisibleAsync();
        }
        finally
        {
            await api.DeleteUserAsync(userId);
        }
    }

    private async Task LoginAsAsync(string email, string password)
    {
        var login = new LoginPage(Page, Settings.BaseUrl);
        await login.OpenAsync();
        await login.FillEmailAsync(email);
        await login.FillPasswordAsync(password);
        await login.SubmitAsync();
        await Expect(Page.GetByLabel("Menu akun")).ToBeVisibleAsync();
    }
}
