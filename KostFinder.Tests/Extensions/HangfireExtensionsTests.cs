using FluentAssertions;
using KostFinder.API.Extensions;

namespace KostFinder.Tests.Extensions;

[TestFixture]
public class HangfireExtensionsTests
{
    [Test]
    public void ResolveTimeZone_WindowsZoneAvailable_ReturnsWindowsZone()
    {
        // Arrange
        var windowsZone = TimeZoneInfo.CreateCustomTimeZone(
            "test-windows",
            TimeSpan.FromHours(7),
            "Test Windows",
            "Test Windows");

        // Act
        var result = HangfireExtensions.ResolveTimeZone(id =>
            id == "SE Asia Standard Time" ? windowsZone : throw new TimeZoneNotFoundException());

        // Assert
        result.Should().BeSameAs(windowsZone);
    }

    [Test]
    public void ResolveTimeZone_WindowsZoneMissing_ReturnsIanaZone()
    {
        // Arrange
        var ianaZone = TimeZoneInfo.CreateCustomTimeZone(
            "test-iana",
            TimeSpan.FromHours(7),
            "Test IANA",
            "Test IANA");

        // Act
        var result = HangfireExtensions.ResolveTimeZone(id =>
            id == "Asia/Jakarta" ? ianaZone : throw new TimeZoneNotFoundException());

        // Assert
        result.Should().BeSameAs(ianaZone);
    }

    [Test]
    public void ResolveTimeZone_AllZonesMissing_ReturnsUtc()
    {
        // Act
        var result = HangfireExtensions.ResolveTimeZone(_ => throw new TimeZoneNotFoundException());

        // Assert
        result.Should().BeSameAs(TimeZoneInfo.Utc);
    }
}
