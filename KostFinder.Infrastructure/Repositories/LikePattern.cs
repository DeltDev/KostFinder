namespace KostFinder.Infrastructure.Repositories;

internal static class LikePattern
{
    internal static string Escape(string value)
    {
        return value
            .Replace("\\", @"\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
    }

    internal static string Contains(string value)
    {
        return $"%{Escape(value)}%";
    }
}