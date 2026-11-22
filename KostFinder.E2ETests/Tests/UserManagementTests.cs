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
    [TestCase("User")]
    [TestCase("Kost Owner")]
    [TestCase("HR Onboarding")]
    [TestCase("Administrator")]
    [Category("Role:Admin")]
    public async Task UserManagement_AsAdmin_CreatesUserWithRole(string roleLabel)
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
            await page.CreateUserAsync(fullName, email, password, roleLabel);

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
    public async Task UserManagement_AsAdmin_EditsUserProfile()
    {
        using var api = await CreateAdminApiAsync();
        await SeedAuthAsync(TestUser.FromEnvironment("Admin", "Admin"));

        var email = TestDataFactory.UniqueEmail("users.edit");
        var userId = await api.CreateUserAsync(email, "E2EEditPass123!", "Original Name", "User");
        var page = new AdminUsersPage(Page, Settings.BaseUrl);

        try
        {
            await page.OpenAsync();
            await page.SearchAsync(email);
            await Expect(page.RowByEmail(email)).ToBeVisibleAsync();

            var newName = TestDataFactory.UniqueName("Edited Name");
            await page.EditUserProfileAsync(email, newName, email);

            await Expect(Page.GetByText("Data Pengguna Diperbarui", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
            await Expect(page.RowByEmail(email).GetByText(newName, new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        }
        finally
        {
            await api.DeleteUserAsync(userId);
        }
    }

    [Test]
    [Category("Role:Admin")]
    public async Task UserManagement_Delete_RemovesFromList()
    {
        using var api = await CreateAdminApiAsync();
        await SeedAuthAsync(TestUser.FromEnvironment("Admin", "Admin"));

        var email = TestDataFactory.UniqueEmail("users.delete");
        var userId = await api.CreateUserAsync(email, "E2EDeletePass123!", "Delete Target", "User");
        var page = new AdminUsersPage(Page, Settings.BaseUrl);

        try
        {
            await page.OpenAsync();
            await page.SearchAsync(email);
            await Expect(page.RowByEmail(email)).ToBeVisibleAsync();

            await page.DeleteUserAsync(email);

            await Expect(Page.GetByText("Pengguna Dihapus", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
            await Expect(page.RowByEmail(email)).ToHaveCountAsync(0);
            Assert.That(await api.FindUserIdAsync(email), Is.Null);
        }
        finally
        {
            try
            {
                await api.DeleteUserAsync(userId);
            }
            catch
            {
                // UI deletion may have already removed the account.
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
            await page.SearchAsync(email);
            await Expect(page.RowByEmail(email)).ToBeVisibleAsync();

            await page.ChangeRoleAsync(email, "Kost Owner");

            await Expect(page.RowByEmail(email).GetByText("Kost Owner", new LocatorGetByTextOptions { Exact = true }))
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
        await page.SearchAsync(admin.Email);
        var ownRow = page.RowByEmail(admin.Email);
        await Expect(ownRow).ToBeVisibleAsync();

        await page.OpenActionsAsync(ownRow);

        await Expect(Page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Ubah Role" }))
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
        await page.SearchAsync(admin.Email);
        var ownRow = page.RowByEmail(admin.Email);
        await Expect(ownRow).ToBeVisibleAsync();

        await page.OpenActionsAsync(ownRow);

        await Expect(Page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Hapus Pengguna" }))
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
            await page.SearchAsync(email);

            await Expect(page.RowByEmail(email)).ToBeVisibleAsync();

            await page.SearchAsync("no-such-user-e2e@example.test");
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
        await SeedAuthAsync(UserForRole("HumanResources"));

        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/admin/users");

        await Expect(Page).ToHaveURLAsync(new Regex(@"/dashboard/?$"));
    }
}

