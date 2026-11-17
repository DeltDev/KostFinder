namespace KostFinder.Application.Common.Helpers;

public static class EnumListParser
{
    public static bool TryParse<TEnum>(string? rawValues, out IReadOnlyList<TEnum> values)
        where TEnum : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(rawValues))
        {
            values = [];
            return true;
        }

        var segments = rawValues.Split(',');
        var parsedList = new List<TEnum>(segments.Length);
        var seen = new HashSet<TEnum>();

        foreach (var segment in segments)
        {
            var trimmed = segment.Trim();
            if (
                trimmed.Length == 0
                || int.TryParse(trimmed, out _)
                || !Enum.TryParse<TEnum>(trimmed, ignoreCase: true, out var parsedValue)
                || !Enum.IsDefined(parsedValue)
            )
            {
                values = [];
                return false;
            }

            if (seen.Add(parsedValue))
            {
                parsedList.Add(parsedValue);
            }
        }

        values = parsedList;

        return true;
    }
}
