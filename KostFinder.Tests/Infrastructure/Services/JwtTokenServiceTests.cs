using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using FluentAssertions;
using KostFinder.Application.Configurations;
using KostFinder.Infrastructure.Services;
using Microsoft.Extensions.Options;

namespace KostFinder.Tests.Infrastructure.Services;

[TestFixture]
public class JwtTokenServiceTests
{
    private const string SecretKey = "super-secret-key-for-testing-purposes-only!";
    private const string Issuer = "KostFinderTest";
    private const string Audience = "KostFinderTestClient";
    private const int ExpiryInMinutes = 60;

    private JwtTokenService _service = null!;

    [SetUp]
    public void SetUp()
    {
        var options = Options.Create(new JwtOptions
        {
            SecretKey = SecretKey,
            Issuer = Issuer,
            Audience = Audience,
            ExpiryInMinutes = ExpiryInMinutes,
            RefreshTokenExpiryInDays = 7
        });

        _service = new JwtTokenService(options);
    }

    [Test]
    public void GenerateToken_ValidArguments_ReturnsTokenWithExpectedClaims()
    {
        // Arrange
        var userId = Guid.NewGuid();
        const string email = "tenant@kostfinder.test";
        const string fullName = "Kost Finder Tenant";

        // Act
        var token = _service.GenerateToken(userId, email, fullName, ["Tenant"]);

        // Assert
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        jwt.Issuer.Should().Be(Issuer);
        jwt.Audiences.Should().ContainSingle().Which.Should().Be(Audience);
        jwt.Claims.Should().Contain(c =>
            c.Type == JwtRegisteredClaimNames.Sub && c.Value == userId.ToString());
        jwt.Claims.Should().Contain(c =>
            c.Type == JwtRegisteredClaimNames.Email && c.Value == email);
        jwt.Claims.Should().Contain(c =>
            c.Type == ClaimTypes.NameIdentifier && c.Value == userId.ToString());
        jwt.Claims.Should().Contain(c =>
            c.Type == ClaimTypes.Name && c.Value == fullName);
        jwt.Claims.Should().Contain(c =>
            c.Type == JwtRegisteredClaimNames.Jti && !string.IsNullOrWhiteSpace(c.Value));
        jwt.SignatureAlgorithm.Should().Be("HS256");
    }

    [Test]
    public void GenerateToken_ValidArguments_ReturnsTokenExpiringAfterConfiguredLifetime()
    {
        // Arrange
        var before = DateTime.UtcNow;

        // Act
        var token = _service.GenerateToken(
            Guid.NewGuid(),
            "tenant@kostfinder.test",
            "Kost Finder Tenant",
            []);

        // Assert
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        jwt.ValidTo.Should().BeCloseTo(
            before.AddMinutes(ExpiryInMinutes),
            TimeSpan.FromMinutes(1));
    }

    [Test]
    public void GenerateToken_NoRoles_ReturnsTokenWithoutRoleClaims()
    {
        // Act
        var token = _service.GenerateToken(
            Guid.NewGuid(),
            "tenant@kostfinder.test",
            "Kost Finder Tenant",
            []);

        // Assert
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        jwt.Claims.Should().NotContain(c => c.Type == ClaimTypes.Role);
    }

    [Test]
    public void GenerateToken_MultipleRoles_IncludesAllRoleClaims()
    {
        // Arrange
        string[] roles = ["Owner", "Hr"];

        // Act
        var token = _service.GenerateToken(
            Guid.NewGuid(),
            "owner@kostfinder.test",
            "Kost Finder Owner",
            roles);

        // Assert
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        jwt.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .Should().BeEquivalentTo(roles);
    }

    [Test]
    public void GenerateToken_SameArgumentsTwice_ReturnsTokensWithDifferentIdentifiers()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var firstToken = _service.GenerateToken(userId, "tenant@kostfinder.test", "Tenant", []);
        var secondToken = _service.GenerateToken(userId, "tenant@kostfinder.test", "Tenant", []);

        // Assert
        var handler = new JwtSecurityTokenHandler();
        var firstJti = handler.ReadJwtToken(firstToken)
            .Claims.Single(c => c.Type == JwtRegisteredClaimNames.Jti).Value;
        var secondJti = handler.ReadJwtToken(secondToken)
            .Claims.Single(c => c.Type == JwtRegisteredClaimNames.Jti).Value;

        firstJti.Should().NotBe(secondJti);
    }

    [Test]
    public void GenerateRefreshToken_WhenCalled_ReturnsBase64EncodedSixtyFourBytes()
    {
        // Act
        var refreshToken = _service.GenerateRefreshToken();

        // Assert
        var bytes = Convert.FromBase64String(refreshToken);
        bytes.Should().HaveCount(64);
    }

    [Test]
    public void GenerateRefreshToken_WhenCalledTwice_ReturnsUniqueTokens()
    {
        // Act
        var firstToken = _service.GenerateRefreshToken();
        var secondToken = _service.GenerateRefreshToken();

        // Assert
        firstToken.Should().NotBe(secondToken);
    }
}
