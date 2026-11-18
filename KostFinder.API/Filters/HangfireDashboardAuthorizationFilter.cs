using Hangfire.Dashboard;

namespace KostFinder.API.Filters;

/// <summary>
/// Authorizes access to the Hangfire Dashboard.
/// In development environments, allows local/development access.
/// In production, requires the user to be authenticated with the "Admin" role.
/// </summary>
public sealed class HangfireDashboardAuthorizationFilter(IHostEnvironment environment)
    : IDashboardAuthorizationFilter
{
    private readonly IHostEnvironment _environment =
        environment ?? throw new ArgumentNullException(nameof(environment));

    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();

        if (_environment.IsDevelopment())
        {
            return true;
        }

        return httpContext.User.Identity?.IsAuthenticated == true
            && httpContext.User.IsInRole("Admin");
    }
}
