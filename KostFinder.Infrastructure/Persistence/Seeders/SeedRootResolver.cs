namespace KostFinder.Infrastructure.Persistence.Seeders;

/// <summary>
/// Resolves the configured seed root. Paths in appsettings are written relative to the solution root,
/// but the API's content root is the KostFinder.API project folder when running locally, so ancestors
/// of the content root are searched as well.
/// </summary>
public static class SeedRootResolver
{
    public static string Resolve(string configuredRoot, string contentRoot)
    {
        if (Path.IsPathRooted(configuredRoot))
            return Path.GetFullPath(configuredRoot);

        var direct = Path.GetFullPath(Path.Combine(contentRoot, configuredRoot));
        if (Directory.Exists(direct))
            return direct;

        for (var directory = new DirectoryInfo(contentRoot).Parent;
             directory is not null;
             directory = directory.Parent)
        {
            var candidate = Path.GetFullPath(Path.Combine(directory.FullName, configuredRoot));
            if (Directory.Exists(candidate))
                return candidate;
        }

        return direct;
    }
}
