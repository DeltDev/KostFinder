namespace KostFinder.Application.Configurations;

public class SoftDeleteCleanupOptions
{
    public const string SectionName = "SoftDeleteCleanup";

    public FeatureCleanupOptions Kost { get; init; } = new()
    {
        RetentionDays = 30,
        CronExpression = "0 0 * * *",
        BatchSize = 50,
        DeletePhysicalFiles = true
    };

    public FeatureCleanupOptions Room { get; init; } = new()
    {
        RetentionDays = 30,
        CronExpression = "0 0 * * *",
        BatchSize = 50,
        DeletePhysicalFiles = true
    };

    public FeatureCleanupOptions Office { get; init; } = new()
    {
        RetentionDays = 30,
        CronExpression = "0 0 * * *",
        BatchSize = 100,
        DeletePhysicalFiles = false
    };

    public FeatureCleanupOptions User { get; init; } = new()
    {
        RetentionDays = 90,
        CronExpression = "0 0 * * *",
        BatchSize = 50,
        DeletePhysicalFiles = false
    };
}

public class FeatureCleanupOptions
{
    public int RetentionDays { get; init; } = 30;
    public string CronExpression { get; init; } = "0 0 * * *";
    public int BatchSize { get; init; } = 50;
    public bool DeletePhysicalFiles { get; init; } = true;
}