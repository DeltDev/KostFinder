using KostFinder.Application.DTOs.Kosts;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Common.Helpers;

/// <summary>
///     Builds pre-computed <see cref="KostOfficeDistance" /> records between kost properties and offices.
/// </summary>
public static class KostOfficeDistanceHelper
{
    public static IReadOnlyList<KostOfficeDistance> BuildForKost(
        Guid kostId,
        decimal latitude,
        decimal longitude,
        IEnumerable<Office> activeOffices,
        DateTime timestamp
    )
    {
        return activeOffices
            .Select(office => new KostOfficeDistance
            {
                KostId = kostId,
                OfficeId = office.Id,
                DistanceMeters = GeoDistanceCalculator.CalculateDistanceMeters(
                    latitude,
                    longitude,
                    office.Latitude,
                    office.Longitude
                ),
                UpdatedAt = timestamp
            })
            .ToList();
    }

    public static IReadOnlyList<KostOfficeDistance> BuildForOffice(
        Guid officeId,
        decimal latitude,
        decimal longitude,
        IEnumerable<KostCoordinateDto> kostCoordinates,
        DateTime timestamp
    )
    {
        return kostCoordinates
            .Select(kost => new KostOfficeDistance
            {
                KostId = kost.Id,
                OfficeId = officeId,
                DistanceMeters = GeoDistanceCalculator.CalculateDistanceMeters(
                    kost.Latitude,
                    kost.Longitude,
                    latitude,
                    longitude
                ),
                UpdatedAt = timestamp
            })
            .ToList();
    }
}