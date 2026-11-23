using System.Text.RegularExpressions;

namespace KostFinder.E2ETests.Utilities;

/// <summary>
/// Compile-time generated regular expressions shared by page objects and tests.
/// Generated regexes are singletons and avoid runtime pattern parsing.
/// </summary>
public static partial class E2ERegularExpressions
{
    [GeneratedRegex("[?&]search=")]
    public static partial Regex SearchQueryPrefix();

    [GeneratedRegex("[?&]search=[^&]+")]
    public static partial Regex SearchQuery();

    [GeneratedRegex("officeId=[0-9a-f-]{36}")]
    public static partial Regex OfficeIdQuery();

    [GeneratedRegex("maxPrice=1000000")]
    public static partial Regex MaxPriceQuery();

    [GeneratedRegex(@"maxDistance=\d+")]
    public static partial Regex MaxDistanceQuery();

    [GeneratedRegex("kostId=[0-9a-f-]{36}")]
    public static partial Regex KostIdQuery();

    [GeneratedRegex("/dashboard/?$")]
    public static partial Regex DashboardRoute();

    [GeneratedRegex("/$")]
    public static partial Regex RootRoute();

    [GeneratedRegex("/profile/?$")]
    public static partial Regex ProfileRoute();

    [GeneratedRegex("/manage/kosts/?$")]
    public static partial Regex ManageKostsRoute();

    [GeneratedRegex(@"/kosts(\?|$)")]
    public static partial Regex KostsRoute();

    [GeneratedRegex("/auth/login/?$")]
    public static partial Regex LoginRoute();

    [GeneratedRegex(@"/auth/login\?redirect=")]
    public static partial Regex LoginRedirectPrefix();

    [GeneratedRegex(@"/auth/login\?redirect=%2Fprofile")]
    public static partial Regex ProfileRedirectRoute();

    [GeneratedRegex(@"/auth/login(\?redirect=.*)?$")]
    public static partial Regex LoginWithOptionalRedirectRoute();
}
