using FluentAssertions;
using KostFinder.Application.Common.Helpers;

namespace KostFinder.Tests.Common;

[TestFixture]
public class PhoneNumberNormalizerTests
{
    [Test]
    public void NormalizeToIndonesianWhatsApp_LeadingZeroWithSeparators_Returns62Format()
    {
        // Arrange
        const string rawNumber = "0812-3456-7890";

        // Act
        var normalized = PhoneNumberNormalizer.NormalizeToIndonesianWhatsApp(rawNumber);

        // Assert
        normalized.Should().Be("6281234567890");
    }

    [Test]
    public void NormalizeToIndonesianWhatsApp_Plus62WithSpacesAndParentheses_Returns62Format()
    {
        // Arrange
        const string rawNumber = "+62 (812) 3456.7890";

        // Act
        var normalized = PhoneNumberNormalizer.NormalizeToIndonesianWhatsApp(rawNumber);

        // Assert
        normalized.Should().Be("6281234567890");
    }

    [Test]
    public void NormalizeToIndonesianWhatsApp_AlreadyNormalized_ReturnsUnchanged()
    {
        // Arrange
        const string rawNumber = "6281234567890";

        // Act
        var normalized = PhoneNumberNormalizer.NormalizeToIndonesianWhatsApp(rawNumber);

        // Assert
        normalized.Should().Be("6281234567890");
    }

    [Test]
    public void NormalizeToIndonesianWhatsApp_WhitespaceOrNull_ReturnsEmptyString()
    {
        // Act
        var fromNull = PhoneNumberNormalizer.NormalizeToIndonesianWhatsApp(null);
        var fromSpaces = PhoneNumberNormalizer.NormalizeToIndonesianWhatsApp("   ");

        // Assert
        fromNull.Should().BeEmpty();
        fromSpaces.Should().BeEmpty();
    }
}
