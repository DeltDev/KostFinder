using Hangfire;
using Hangfire.Storage.SQLite;
using KostFinder.API.Filters;
using KostFinder.Application.Configurations;
using KostFinder.Application.Interfaces.Jobs;

namespace KostFinder.API.Extensions;

/// <summary>
/// Extension methods for registering and configuring Hangfire background job processing.
/// </summary>
public static class HangfireExtensions
{
    private const string DefaultHangfireDatabase = "hangfire.db";

    /// <summary>
    /// Registers Hangfire services and dedicated SQLite storage with worker configuration.
    /// </summary>
    public static void AddHangfireServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var rawConnection =
            configuration.GetConnectionString("HangfireConnection") ?? DefaultHangfireDatabase;

        // SQLite storage expects a clean file path rather than an ADO.NET connection string prefix.
        var databasePath = rawConnection.StartsWith(
            "Data Source=",
            StringComparison.OrdinalIgnoreCase
        )
            ? rawConnection["Data Source=".Length..].Trim()
            : rawConnection;

        services.AddHangfire(config =>
            config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSQLiteStorage(databasePath)
        );

        services.AddHangfireServer(options => { options.WorkerCount = 2; });
    }

    /// <summary>
    /// Configures the Hangfire Dashboard and schedules recurring background jobs.
    /// </summary>
    public static void UseHangfireWithRecurringJobs(this WebApplication app)
    {
        app.UseHangfireDashboard(
            "/hangfire",
            new DashboardOptions
            {
                Authorization = [new HangfireDashboardAuthorizationFilter(app.Environment)]
            }
        );

        var tempCleanupCron =
            app.Configuration.GetValue<string>(
                $"{FileStorageOptions.SectionName}:TempCleanupCronExpression"
            ) ?? FileStorageOptions.Defaults.TempCleanupCronExpression;

        var cleanupTimeZone = ResolveTimeZone();

        RecurringJob.AddOrUpdate<ICleanupTemporaryStorageJob>(
            recurringJobId: "cleanup-temporary-storage",
            methodCall: job => job.ExecuteAsync(CancellationToken.None),
            cronExpression: tempCleanupCron,
            options: new RecurringJobOptions { TimeZone = cleanupTimeZone }
        );

        var softDeleteOptions =
            app.Configuration.GetSection(SoftDeleteCleanupOptions.SectionName).Get<SoftDeleteCleanupOptions>()
            ?? new SoftDeleteCleanupOptions();

        RecurringJob.AddOrUpdate<IKostSoftDeleteCleanupJob>(
            recurringJobId: "cleanup-soft-deleted-kosts",
            methodCall: job => job.ExecuteAsync(CancellationToken.None),
            cronExpression: softDeleteOptions.Kost.CronExpression,
            options: new RecurringJobOptions { TimeZone = cleanupTimeZone }
        );

        RecurringJob.AddOrUpdate<IRoomSoftDeleteCleanupJob>(
            recurringJobId: "cleanup-soft-deleted-rooms",
            methodCall: job => job.ExecuteAsync(CancellationToken.None),
            cronExpression: softDeleteOptions.Room.CronExpression,
            options: new RecurringJobOptions { TimeZone = cleanupTimeZone }
        );

        RecurringJob.AddOrUpdate<IOfficeSoftDeleteCleanupJob>(
            recurringJobId: "cleanup-soft-deleted-offices",
            methodCall: job => job.ExecuteAsync(CancellationToken.None),
            cronExpression: softDeleteOptions.Office.CronExpression,
            options: new RecurringJobOptions { TimeZone = cleanupTimeZone }
        );

        RecurringJob.AddOrUpdate<IUserSoftDeleteCleanupJob>(
            recurringJobId: "cleanup-soft-deleted-users",
            methodCall: job => job.ExecuteAsync(CancellationToken.None),
            cronExpression: softDeleteOptions.User.CronExpression,
            options: new RecurringJobOptions { TimeZone = cleanupTimeZone }
        );
    }

    private static TimeZoneInfo ResolveTimeZone() =>
        ResolveTimeZone(TimeZoneInfo.FindSystemTimeZoneById);

    internal static TimeZoneInfo ResolveTimeZone(Func<string, TimeZoneInfo> findTimeZone)
    {
        try
        {
            return findTimeZone("SE Asia Standard Time");
        }
        catch (TimeZoneNotFoundException)
        {
            try
            {
                return findTimeZone("Asia/Jakarta");
            }
            catch (TimeZoneNotFoundException)
            {
                return TimeZoneInfo.Utc;
            }
        }
    }
}
