using System.Text.RegularExpressions;
using KostFinder.E2ETests.Models;
using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using KostFinder.E2ETests.Utilities;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Tests;

public class UserManagementTests : BaseTest
{
    [Test]
    [Category("Role:Admin")]
    public async Task UserManagement_AsAdmin_CreatesUserWithRole()
    {
        using var api = await CreateAdminApiAsync();
        await SeedAuthAsync(TestUser.FromEnvironment("Admin", "Admin"));

        var email = TestDataFactory.UniqueEmail("users.create");
        var fullName = TestDataFactory.UniqueName("Created User");
        const string password = "E2ECreatePass123!";
        var page = new AdminUsersPage(Page, Settings.BaseUrl);
        Guid? createdId = null;

        try
        {
            await page.OpenAsync();
            await page.CreateUserAsync(fullName, email, password, "User");

            await Expect(Page.GetByText("Pengguna Ditambahkan")).ToBeVisibleAsync();
            await Expect(page.RowByEmail(email)).ToBeVisibleAsync();

            createdId = await api.FindUserIdAsync(email);
            Assert.That(createdId, Is.Not.Null, "created user should be queryable via API");

            await using var context = await Browser.NewContextAsync();
            var newPage = await context.NewPageAsync();
            var login = new LoginPage(newPage, Settings.BaseUrl);
            await login.OpenAsync();
            await login.FillEmailAsync(email);
            await login.FillPasswordAsync(password);
            await login.SubmitAsync();
            await Expect(newPage.GetByLabel("Menu akun")).ToBeVisibleAsync();
        }
        finally
        {
            if (createdId.HasValue)
            {
                await api.DeleteUserAsync(createdId.Value);
            }
        }
    }

    [Test]
    [Category("Role:Admin")]
    public async Task UserManagement_AsAdmin_ChangesRoleAndPortalAccess()
    {
        using var api = await CreateAdminApiAsync();
        await SeedAuthAsync(TestUser.FromEnvironment("Admin", "Admin"));

        var email = TestDataFactory.UniqueEmail("users.role");
        const string password = "E2ERolePass123!";
        var userId = await api.CreateUserAsync(email, password, "Role Target", "User");
        var page = new AdminUsersPage(Page, Settings.BaseUrl);

        try
        {
            await page.OpenAsync();
            await page.SearchBox.FillAsync(email);
            await Expect(page.RowByEmail(email)).ToBeVisibleAsync();

            await page.ChangeRoleAsync(email, "Kost Owner");

            await Expect(page.RowByEmail(email).GetByText("Kost Owner", new() { Exact = true }))
                .ToBeVisibleAsync();
        }
        finally
        {
            await api.DeleteUserAsync(userId);
        }
    }

    [Test]
    [Category("Role:Admin")]
    public async Task UserManagement_AsAdmin_PreventsSelfDemotion()
    {
        var admin = TestUser.FromEnvironment("Admin", "Admin");
        await SeedAuthAsync(admin);
        var page = new AdminUsersPage(Page, Settings.BaseUrl);

        await page.OpenAsync();
        var ownRow = page.RowByEmail(admin.Email);
        await Expect(ownRow).ToBeVisibleAsync();

        await page.OpenActionsAsync(ownRow);

        await Expect(Page.GetByRole(AriaRole.Menuitem, new() { Name = "Ubah Role" }))
            .ToHaveCountAsync(0);
    }

    [Test]
    [Category("Role:Admin")]
    public async Task UserManagement_AsAdmin_PreventsSelfDeletion()
    {
        var admin = TestUser.FromEnvironment("Admin", "Admin");
        await SeedAuthAsync(admin);
        var page = new AdminUsersPage(Page, Settings.BaseUrl);

        await page.OpenAsync();
        var ownRow = page.RowByEmail(admin.Email);
        await Expect(ownRow).ToBeVisibleAsync();

        await page.OpenActionsAsync(ownRow);

        await Expect(Page.GetByRole(AriaRole.Menuitem, new() { Name = "Hapus Pengguna" }))
            .ToHaveCountAsync(0);
    }

    [Test]
    [Category("Role:Admin")]
    public async Task UserManagement_AsAdmin_SearchesAndFiltersUsers()
    {
        using var api = await CreateAdminApiAsync();
        await SeedAuthAsync(TestUser.FromEnvironment("Admin", "Admin"));

        var email = TestDataFactory.UniqueEmail("users.search");
        var userId = await api.CreateUserAsync(email, "E2ESearchPass123!", "Search Target", "User");
        var page = new AdminUsersPage(Page, Settings.BaseUrl);

        try
        {
            await page.OpenAsync();
            await page.SearchBox.FillAsync(email);

            await Expect(page.RowByEmail(email)).ToBeVisibleAsync();

            await page.SearchBox.FillAsync("no-such-user-e2e@example.test");
            await Expect(Page.GetByText("Tidak ada pengguna yang cocok dengan pencarian atau filter."))
                .ToBeVisibleAsync();
        }
        finally
        {
            await api.DeleteUserAsync(userId);
        }
    }

    [Test]
    public async Task UserManagement_AsHr_RedirectedFromAdminPortal()
    {
        using var api = await CreateAdminApiAsync();
        var email = TestDataFactory.UniqueEmail("users.hr");
        const string password = "E2EHrPass123!";
        var userId = await api.CreateUserAsync(email, password, "HR Tester", "HumanResources");

        try
        {
            await SeedAuthAsync(new TestUser("HR", email, password, "HumanResources"));

            await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/admin/users");

            await Expect(Page).ToHaveURLAsync(new Regex(@"/dashboard/?$"));
        }
        finally
        {
            await api.DeleteUserAsync(userId);
        }
    }
}
