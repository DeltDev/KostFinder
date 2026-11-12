namespace KostFinder.Application.Common.Helpers;

/// <summary>
/// Validates relative local image storage paths and guards against directory traversal.
/// </summary>
public static class ImagePathValidatorHelper
{
    private const string WebpExtension = ".webp";
    private const string ThumbnailSuffix = "_thumb";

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

    /// <summary>
    /// Validates that <paramref name="fileName"/> matches <c>{32 hex chars}.webp</c> or
    /// <c>{32 hex chars}_thumb.webp</c>. When <paramref name="requireThumbnail"/> is specified,
    /// enforces either the thumbnail suffix (<c>true</c>) or full-image format (<c>false</c>).
    /// </summary>
    public static bool IsStrictStoredWebpFileName(string? fileName, bool? requireThumbnail = null)
    {
        if (string.IsNullOrWhiteSpace(fileName)
            || fileName.Contains("..", StringComparison.Ordinal)
            || fileName.Contains('/', StringComparison.Ordinal)
            || fileName.Contains('\\', StringComparison.Ordinal)
            || !fileName.EndsWith(WebpExtension, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var baseName = fileName[..^WebpExtension.Length];
        var hasThumbnailSuffix = baseName.EndsWith(ThumbnailSuffix, StringComparison.Ordinal);

        if (requireThumbnail == true && !hasThumbnailSuffix)
        {
            return false;
        }

        if (requireThumbnail == false && hasThumbnailSuffix)
        {
            return false;
        }

        if (hasThumbnailSuffix)
        {
            baseName = baseName[..^ThumbnailSuffix.Length];
        }

        return baseName.Length == 32 && baseName.All(Uri.IsHexDigit);
    }

    public static bool IsStrictStoredWebpPath(
        string? path,
        bool isThumbnail,
        params string[] allowedPrefixes)
    {
        foreach (var prefix in allowedPrefixes)
        {
            if (ExtractStrictStoredWebpFileName(path, prefix, isThumbnail) is not null)
            {
                return true;
            }
        }

        return false;
    }

    public static string? ExtractStrictStoredWebpFileName(
        string? path,
        string requiredPrefix,
        bool? requireThumbnail = null)
    {
        if (!HasValidPrefix(path, requiredPrefix))
        {
            return null;
        }

        var fileName = path!.Trim()[requiredPrefix.Length..];
        return IsStrictStoredWebpFileName(fileName, requireThumbnail) ? fileName : null;
    }
}
