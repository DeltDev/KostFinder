using FluentAssertions;
using KostFinder.Application.Common.Helpers;

namespace KostFinder.Tests.Common;

[TestFixture]
public class FacilityIdsParserTests
{
    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void TryParse_NullOrWhitespace_ReturnsTrueWithEmptyList(string? rawFacilityIds)
    {
        // Act
        var success = FacilityIdsParser.TryParse(rawFacilityIds, out var facilityIds);

        // Assert
        success.Should().BeTrue();
        facilityIds.Should().BeEmpty();
    }

    [Test]
    public void TryParse_ValidCommaSeparatedIdsWithDuplicates_ReturnsDistinctPositiveIds()
    {
        // Act
        var success = FacilityIdsParser.TryParse(" 1, 3 , 1, 14 ", out var facilityIds);

        // Assert
        success.Should().BeTrue();
        facilityIds.Should().ContainInOrder(1, 3, 14);
    }

    [TestCase("1,,2")]
    [TestCase(",1")]
    [TestCase("1,")]
    [TestCase("1,abc")]
    [TestCase("0")]
    [TestCase("1,-2")]
    public void TryParse_InvalidTokenOrNonPositiveId_ReturnsFalseWithEmptyList(string rawFacilityIds)
    {
        // Act
        var success = FacilityIdsParser.TryParse(rawFacilityIds, out var facilityIds);

        // Assert
        success.Should().BeFalse();
        facilityIds.Should().BeEmpty();
    }
}
