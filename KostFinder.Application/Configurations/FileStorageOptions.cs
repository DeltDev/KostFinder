namespace KostFinder.Application.Configurations;

/// <summary>
/// Strongly-typed configuration for local file storage, bound from the "FileStorage" section.
/// </summary>
public sealed class FileStorageOptions
{
    public const string SectionName = "FileStorage";
    public const string DefaultRootPath = "Storage/Images";
    public const string DefaultRequestPath = "/images";
    public const long DefaultMaxFileSizeBytes = 5 * 1024 * 1024;
    public const int DefaultWebpQuality = 80;
    public const int DefaultMaxImageDimension = 1920;
    public const int DefaultMaxSourceDimension = 12000;
    public const int DefaultThumbnailMaxDimension = 320;
    public const int DefaultThumbnailWebpQuality = 75;
    public const int DefaultTempFileRetentionHours = 24;
    public const string DefaultTempCleanupCronExpression = "0 0 * * *";

    /// <summary>
    /// Root directory on disk. Relative paths are resolved against the host content root.
    /// </summary>
    public string RootPath { get; init; } = DefaultRootPath;

    /// <summary>
    /// Request path the root directory is served from by the static files middleware.
    /// </summary>
    public string RequestPath { get; init; } = DefaultRequestPath;

    /// <summary>
    /// Maximum accepted file size in bytes.
    /// </summary>
    public long MaxFileSizeBytes { get; set; } = DefaultMaxFileSizeBytes;

    /// <summary>
    /// Allowed file extensions, including the leading dot.
    /// </summary>
    public string[] AllowedExtensions { get; init; } = [".jpg", ".jpeg", ".png", ".webp"];

    /// <summary>
    /// WebP encoder quality from 1 to 100. Higher values keep more detail and produce larger files.
    /// </summary>
    public int WebpQuality { get; init; } = DefaultWebpQuality;

    /// <summary>
    /// Longest edge of the stored WebP, in pixels. Larger images are downscaled proportionally.
    /// </summary>
    public int MaxImageDimension { get; set; } = DefaultMaxImageDimension;

    /// <summary>
    /// Largest accepted width or height of the uploaded image, in pixels.
    /// Guards against decompression bombs.
    /// </summary>
    public int MaxSourceDimension { get; set; } = DefaultMaxSourceDimension;

    /// <summary>
    /// Longest edge of the generated thumbnail, in pixels. The thumbnail keeps the source aspect ratio.
    /// </summary>
    public int ThumbnailMaxDimension { get; set; } = DefaultThumbnailMaxDimension;

    /// <summary>
    /// WebP encoder quality from 1 to 100 for the generated thumbnail.
    /// </summary>
    public int ThumbnailWebpQuality { get; init; } = DefaultThumbnailWebpQuality;

    /// <summary>
    /// Maximum age in hours for temporary upload files before they are pruned by the cleanup job.
    /// </summary>
    public int TempFileRetentionHours { get; set; } = DefaultTempFileRetentionHours;

    /// <summary>
    /// Cron expression for the temporary storage cleanup job.
    /// </summary>
    public string TempCleanupCronExpression { get; set; } = DefaultTempCleanupCronExpression;
}
