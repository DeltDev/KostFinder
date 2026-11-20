using System.Text.RegularExpressions;
using KostFinder.E2ETests.Models;
using KostFinder.E2ETests.Setup;
using KostFinder.E2ETests.Utilities;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Tests;

public class RouteGuardTests : BaseTest
{
    [TestCase("/dashboard")]
    [TestCase("/manage/kosts")]
    [TestCase("/hr/recommendations")]
    [TestCase("/admin/users")]
    [TestCase("/profile")]
    public async Task RouteGuard_UnauthenticatedUser_RedirectsToLogin(string path)
    {
        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + path);

        await Expect(Page).ToHaveURLAsync(new Regex(@"/auth/login/?$"));
    }

    [Test]
    public async Task RouteGuard_UserRole_RedirectedFromAdminPortal()
    {
        await using var disposable = await CreateTestUserAsync("User");

        // Admin guard redirects to /dashboard, then the dashboard guard sends
        // non-portal roles to /. The browser's final observable URL is /.
        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/admin/users");
        await Expect(Page).ToHaveURLAsync(new Regex(@"/$"));
    }

    [Test]
    public async Task RouteGuard_OwnerRole_RedirectedFromHrPortal()
    {
        await using var disposable = await CreateTestUserAsync("KostOwner");

        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/hr/recommendations");

        await Expect(Page).ToHaveURLAsync(new Regex(@"/dashboard/?$"));
    }

    private async Task<TestUserLease> CreateTestUserAsync(string role)
    {
        var api = await CreateAdminApiAsync();
        var email = TestDataFactory.UniqueEmail($"guard.{role.ToLowerInvariant()}");
        const string password = "E2EGuardPass123!";
        var userId = await api.CreateUserAsync(email, password, "Guard Tester", role);

        var user = new TestUser("Guard", email, password, role);
        await SeedAuthAsync(user);
        return new TestUserLease(api, userId);
    }

    private sealed class TestUserLease : IAsyncDisposable
    {
        private readonly ApiClient _api;
        private readonly Guid _userId;

        public TestUserLease(ApiClient api, Guid userId)
        {
            _api = api;
            _userId = userId;
        }

        public async ValueTask DisposeAsync()
        {
            try
            {
                await _api.DeleteUserAsync(_userId);
            }
            finally
            {
                _api.Dispose();
            }
        }
    }
}
