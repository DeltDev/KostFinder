using FluentAssertions;
using KostFinder.Application.Common.Helpers;
using KostFinder.Domain.Enums;

namespace KostFinder.Tests.Common;

[TestFixture]
public class EnumListParserTests
{
    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void TryParse_NullOrWhitespace_ReturnsTrueWithEmptyList(string? rawValues)
    {
        // Act
        var success = EnumListParser.TryParse<FacilityCategory>(rawValues, out var values);

        // Assert
        success.Should().BeTrue();
        values.Should().BeEmpty();
    }

    [Test]
    public void TryParse_ValidSingleValue_ReturnsParsedValue()
    {
        // Act
        var success = EnumListParser.TryParse<FacilityCategory>("Room", out var values);

        // Assert
        success.Should().BeTrue();
        values.Should().ContainSingle().Which.Should().Be(FacilityCategory.Room);
    }

    [Test]
    public void TryParse_ValidMultipleCommaSeparatedValues_ReturnsDistinctValues()
    {
        // Act
        var success = EnumListParser.TryParse<FacilityCategory>(
            " Shared, Environment, Policy, Shared ",
            out var values);

        // Assert
        success.Should().BeTrue();
        values.Should().ContainInOrder(
            FacilityCategory.Shared,
            FacilityCategory.Environment,
            FacilityCategory.Policy);
    }

    [TestCase("room", FacilityCategory.Room)]
    [TestCase("SHARED", FacilityCategory.Shared)]
    [TestCase("environment", FacilityCategory.Environment)]
    [TestCase("policy", FacilityCategory.Policy)]
    public void TryParse_CaseInsensitiveValues_Succeeds(string rawValue, FacilityCategory expected)
    {
        // Act
        var success = EnumListParser.TryParse<FacilityCategory>(rawValue, out var values);

        // Assert
        success.Should().BeTrue();
        values.Should().ContainSingle().Which.Should().Be(expected);
    }

    [Test]
    public void TryParse_DifferentEnumType_ParsesSuccessfully()
    {
        // Act
        var success = EnumListParser.TryParse<KostType>("Male, Female, Mixed", out var values);

        // Assert
        success.Should().BeTrue();
        values.Should().ContainInOrder(KostType.Male, KostType.Female, KostType.Mixed);
    }

    [TestCase("InvalidValue")]
    [TestCase("Room,Unknown")]
    [TestCase("123")]
    [TestCase("Room,,Shared")]
    [TestCase(",Room")]
    [TestCase("Room,")]
    public void TryParse_InvalidValueToken_ReturnsFalseWithEmptyList(string rawValues)
    {
        // Act
        var success = EnumListParser.TryParse<FacilityCategory>(rawValues, out var values);

        // Assert
        success.Should().BeFalse();
        values.Should().BeEmpty();
    }
}
