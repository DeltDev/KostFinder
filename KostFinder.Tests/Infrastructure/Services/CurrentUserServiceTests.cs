using System.Security.Claims;
using FluentAssertions;
using KostFinder.Infrastructure.Services;
using Microsoft.AspNetCore.Http;

namespace KostFinder.Tests.Infrastructure.Services;

[TestFixture]
public class CurrentUserServiceTests
{
    [Test]
    public void UserId_ValidNameIdentifierClaim_ReturnsParsedGuidAndRoles()
    {
        // Arrange
        var expectedId = Guid.NewGuid();
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, expectedId.ToString()),
            new Claim(ClaimTypes.Role, "KostOwner"),
            new Claim(ClaimTypes.Role, "KostOwner")
        ], "Bearer");

        var accessor = new HttpContextAccessor
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };

        var service = new CurrentUserService(accessor);

        // Act & Assert
        service.IsAuthenticated.Should().BeTrue();
        service.UserId.Should().Be(expectedId);
        service.Roles.Should().ContainSingle().Which.Should().Be("KostOwner");
        service.IsInRole("kostowner").Should().BeTrue();
        service.IsInRole("Admin").Should().BeFalse();
    }

    [Test]
    public void UserId_UnauthenticatedContext_ReturnsNullAndEmptyRoles()
    {
        // Arrange
        var accessor = new HttpContextAccessor
        {
            HttpContext = new DefaultHttpContext()
        };
        var service = new CurrentUserService(accessor);

        // Act & Assert
        service.IsAuthenticated.Should().BeFalse();
        service.UserId.Should().BeNull();
        service.Roles.Should().BeEmpty();
        service.IsInRole("Admin").Should().BeFalse();
    }
}
