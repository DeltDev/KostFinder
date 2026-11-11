using System.Globalization;

namespace KostFinder.Application.Common.Helpers;

public static class FacilityIdsParser
{
    public static bool TryParse(string? rawFacilityIds, out IReadOnlyList<int> facilityIds)
    {
        if (string.IsNullOrWhiteSpace(rawFacilityIds))
        {
            facilityIds = [];
            return true;
        }

        var segments = rawFacilityIds.Split(',');
        var parsedIds = new List<int>(segments.Length);
        var seen = new HashSet<int>();

        foreach (var segment in segments)
        {
            var trimmed = segment.Trim();
            if (trimmed.Length == 0
                || !int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id)
                || id <= 0)
            {
                facilityIds = [];
                return false;
            }

            if (seen.Add(id))
            {
                parsedIds.Add(id);
            }
        }

        facilityIds = parsedIds;
        return true;
    }
}
