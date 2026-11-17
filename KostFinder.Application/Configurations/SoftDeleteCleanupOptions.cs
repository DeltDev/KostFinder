namespace KostFinder.Application.Configurations;

public class SoftDeleteCleanupOptions
{
    public const string SectionName = "SoftDeleteCleanup";

    public FeatureCleanupOptions Kost { get; set; } = new()
    {
        RetentionDays = 30,
        CronExpression = "0 2 * * *",
        BatchSize = 50,
        DeletePhysicalFiles = true
    };

    public FeatureCleanupOptions Room { get; set; } = new()
    {
        RetentionDays = 30,
        CronExpression = "10 2 * * *",
        BatchSize = 50,
        DeletePhysicalFiles = true
    };

    public FeatureCleanupOptions Office { get; set; } = new()
    {
        RetentionDays = 30,
        CronExpression = "20 2 * * *",
        BatchSize = 100,
        DeletePhysicalFiles = false
    };

    public FeatureCleanupOptions User { get; set; } = new()
    {
        RetentionDays = 90,
        CronExpression = "30 2 * * 0",
        BatchSize = 50,
        DeletePhysicalFiles = false
    };
}

public class FeatureCleanupOptions
{
    public int RetentionDays { get; set; } = 30;
    public string CronExpression { get; set; } = "0 2 * * *";
    public int BatchSize { get; set; } = 50;
    public bool DeletePhysicalFiles { get; set; } = true;
}
