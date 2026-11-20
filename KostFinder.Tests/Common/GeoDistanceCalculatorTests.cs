using FluentAssertions;
using KostFinder.Application.Common.Helpers;

namespace KostFinder.Tests.Common;

[TestFixture]
public class GeoDistanceCalculatorTests
{
    [Test]
    public void CalculateDistanceMeters_IdenticalCoordinates_ReturnsZero()
    {
        // Arrange
        const decimal latitude = -7.366326645028756m;
        const decimal longitude = 110.51434726468285m;

        // Act
        var distance = GeoDistanceCalculator.CalculateDistanceMeters(latitude, longitude, latitude, longitude);

        // Assert
        distance.Should().Be(0);
    }

    [Test]
    public void CalculateDistanceMeters_SalatigaOffices_ReturnsExpectedDistanceMeters()
    {
        // Arrange
        const decimal salatigaMainLat = -7.366326645028756m;
        const decimal salatigaMainLon = 110.51434726468285m;
        const decimal salatigaNewLat = -7.354570946569807m;
        const decimal salatigaNewLon = 110.51236536921692m;

        // Act
        var distance = GeoDistanceCalculator.CalculateDistanceMeters(
            salatigaMainLat,
            salatigaMainLon,
            salatigaNewLat,
            salatigaNewLon);

        // Assert
        distance.Should().BeInRange(1300, 1350);
    }

    [Test]
    public void CalculateDistanceMeters_ReversedCoordinates_ReturnsSymmetricDistance()
    {
        // Arrange
        const decimal latA = -7.366326645028756m;
        const decimal lonA = 110.51434726468285m;
        const decimal latB = -6.9652793950880145m;
        const decimal lonB = 110.33266184410834m;

        // Act
        var distanceAb = GeoDistanceCalculator.CalculateDistanceMeters(latA, lonA, latB, lonB);
        var distanceBa = GeoDistanceCalculator.CalculateDistanceMeters(latB, lonB, latA, lonA);

        // Assert
        distanceAb.Should().Be(distanceBa);
        distanceAb.Should().BeGreaterThan(40000);
    }
}
