namespace KostFinder.Application.Common.Helpers;

/// <summary>
///     Provides straight-line geographic distance calculations using the Haversine formula.
/// </summary>
public static class GeoDistanceCalculator
{
    private const double EarthRadiusMeters = 6_371_000.0;

    /// <summary>
    ///     Calculates the straight-line distance in meters between two WGS84 coordinates.
    /// </summary>
    public static int CalculateDistanceMeters(
        decimal latitude1,
        decimal longitude1,
        decimal latitude2,
        decimal longitude2
    )
    {
        var lat1Rad = DegreesToRadians((double)latitude1);
        var lon1Rad = DegreesToRadians((double)longitude1);
        var lat2Rad = DegreesToRadians((double)latitude2);
        var lon2Rad = DegreesToRadians((double)longitude2);

        var deltaLat = lat2Rad - lat1Rad;
        var deltaLon = lon2Rad - lon1Rad;

        var sinHalfLat = Math.Sin(deltaLat / 2.0);
        var sinHalfLon = Math.Sin(deltaLon / 2.0);

        var haversine = sinHalfLat * sinHalfLat +
                        Math.Cos(lat1Rad) * Math.Cos(lat2Rad) *
                        sinHalfLon * sinHalfLon;

        var centralAngle = 2.0 * Math.Asin(Math.Min(1.0, Math.Sqrt(haversine)));

        return (int)Math.Round(EarthRadiusMeters * centralAngle, MidpointRounding.AwayFromZero);
    }

    private static double DegreesToRadians(double degrees)
    {
        return degrees * (Math.PI / 180.0);
    }
}