namespace KostFinder.Application.Configurations;

/// <summary>
/// Strongly-typed configuration for local file storage, bound from the "FileStorage" section.
/// </summary>
public sealed class FileStorageOptions
{
    public const string SectionName = "FileStorage";

    /// <summary>
    /// Default values used when the configuration section is missing or contains invalid values.
    /// </summary>
    public static class Defaults
    {
        public const string RootPath = "Storage/Images";
        public const string RequestPath = "/images";
        public const long MaxFileSizeBytes = 5 * 1024 * 1024;
        public const int WebpQuality = 80;
        public const int MaxImageDimension = 1920;
        public const int MaxSourceDimension = 12000;
        public const int ThumbnailMaxDimension = 320;
        public const int ThumbnailWebpQuality = 75;
        public const int TempFileRetentionHours = 24;
        public const string TempCleanupCronExpression = "0 0 * * *";
    }

    /// <summary>
    /// Root directory on disk. Relative paths are resolved against the host content root.
    /// </summary>
    public string RootPath { get; init; } = Defaults.RootPath;

    /// <summary>
    /// Request path the root directory is served from by the static files middleware.
    /// </summary>
    public string RequestPath { get; init; } = Defaults.RequestPath;

    /// <summary>
    /// Maximum accepted file size in bytes.
    /// </summary>
    public long MaxFileSizeBytes { get; set; } = Defaults.MaxFileSizeBytes;

    /// <summary>
    /// Allowed file extensions, including the leading dot.
    /// </summary>
    public string[] AllowedExtensions { get; init; } = [".jpg", ".jpeg", ".png", ".webp"];

    /// <summary>
    /// WebP encoder quality from 1 to 100. Higher values keep more detail and produce larger files.
    /// </summary>
    public int WebpQuality { get; init; } = Defaults.WebpQuality;

    /// <summary>
    /// Longest edge of the stored WebP, in pixels. Larger images are downscaled proportionally.
    /// </summary>
    public int MaxImageDimension { get; set; } = Defaults.MaxImageDimension;

    /// <summary>
    /// Largest accepted width or height of the uploaded image, in pixels.
    /// Guards against decompression bombs.
    /// </summary>
    public int MaxSourceDimension { get; set; } = Defaults.MaxSourceDimension;

    /// <summary>
    /// Longest edge of the generated thumbnail, in pixels. The thumbnail keeps the source aspect ratio.
    /// </summary>
    public int ThumbnailMaxDimension { get; init; } = Defaults.ThumbnailMaxDimension;

    /// <summary>
    /// WebP encoder quality from 1 to 100 for the generated thumbnail.
    /// </summary>
    public int ThumbnailWebpQuality { get; init; } = Defaults.ThumbnailWebpQuality;

    /// <summary>
    /// Maximum age in hours for temporary upload files before they are pruned by the cleanup job.
    /// </summary>
    public int TempFileRetentionHours { get; set; } = Defaults.TempFileRetentionHours;

    /// <summary>
    /// Cron expression for the temporary storage cleanup job.
    /// </summary>
    public string TempCleanupCronExpression { get; init; } = Defaults.TempCleanupCronExpression;
}
