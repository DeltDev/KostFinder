namespace KostFinder.Application.Common.Helpers;

/// <summary>
/// Validates relative local image storage paths and guards against directory traversal.
/// </summary>
public static class ImagePathValidatorHelper
{
    public static bool HasValidPrefix(string? path, string requiredPrefix)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return false;
        }

        var trimmed = path.Trim();
        return trimmed.Length > requiredPrefix.Length
            && trimmed.StartsWith(requiredPrefix, StringComparison.OrdinalIgnoreCase)
            && !trimmed.Contains("..", StringComparison.Ordinal)
            && !trimmed.Contains('\\', StringComparison.Ordinal);
    }
}
