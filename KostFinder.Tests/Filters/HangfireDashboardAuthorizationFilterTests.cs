using System.Security.Claims;
using FluentAssertions;
using Hangfire;
using Hangfire.AspNetCore;
using Hangfire.Dashboard;
using KostFinder.API.Filters;
using KostFinder.Tests.Support;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Moq;

namespace KostFinder.Tests.Filters;

[TestFixture]
public class HangfireDashboardAuthorizationFilterTests
{
    [Test]
    public void Authorize_DevelopmentEnvironment_AllowsAnonymousAccess()
    {
        // Arrange
        var environment = new FakeHostEnvironment("/tmp")
        {
            EnvironmentName = Environments.Development
        };
        var filter = new HangfireDashboardAuthorizationFilter(environment);
        var context = CreateDashboardContext(new ClaimsPrincipal(new ClaimsIdentity()));

        // Act
        var authorized = filter.Authorize(context);

        // Assert
        authorized.Should().BeTrue();
    }

    [Test]
    public void Authorize_ProductionEnvironmentUnauthenticatedUser_DeniesAccess()
    {
        // Arrange
        var filter = CreateProductionFilter();
        var context = CreateDashboardContext(new ClaimsPrincipal(new ClaimsIdentity()));

        // Act
        var authorized = filter.Authorize(context);

        // Assert
        authorized.Should().BeFalse();
    }

    [Test]
    public void Authorize_ProductionEnvironmentAuthenticatedNonAdmin_DeniesAccess()
    {
        // Arrange
        var filter = CreateProductionFilter();
        var context = CreateDashboardContext(
            CreatePrincipal(authenticated: true, roles: ["Owner"]));

        // Act
        var authorized = filter.Authorize(context);

        // Assert
        authorized.Should().BeFalse();
    }

    [Test]
    public void Authorize_ProductionEnvironmentAuthenticatedAdmin_AllowsAccess()
    {
        // Arrange
        var filter = CreateProductionFilter();
        var context = CreateDashboardContext(
            CreatePrincipal(authenticated: true, roles: ["Admin"]));

        // Act
        var authorized = filter.Authorize(context);

        // Assert
        authorized.Should().BeTrue();
    }

    [Test]
    public void Constructor_NullEnvironment_ThrowsArgumentNullException()
    {
        // Act
        var act = () => new HangfireDashboardAuthorizationFilter(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>().WithParameterName("environment");
    }

    private static HangfireDashboardAuthorizationFilter CreateProductionFilter()
    {
        return new HangfireDashboardAuthorizationFilter(
            new FakeHostEnvironment("/tmp") { EnvironmentName = Environments.Production });
    }

    private static DashboardContext CreateDashboardContext(ClaimsPrincipal user)
    {
        return new AspNetCoreDashboardContext(
            Mock.Of<JobStorage>(),
            new DashboardOptions { IgnoreAntiforgeryToken = true },
            new DefaultHttpContext { User = user });
    }

    private static ClaimsPrincipal CreatePrincipal(bool authenticated, string[] roles)
    {
        var claims = roles.Select(role => new Claim(ClaimTypes.Role, role));
        var identity = new ClaimsIdentity(
            claims,
            authenticated ? "TestAuth" : null
        );

        return new ClaimsPrincipal(identity);
    }
}
