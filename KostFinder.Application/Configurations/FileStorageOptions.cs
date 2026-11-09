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

    /// <summary>
    /// Root directory on disk. Relative paths are resolved against the host content root.
    /// </summary>
    public string RootPath { get; set; } = DefaultRootPath;

    /// <summary>
    /// Request path the root directory is served from by the static files middleware.
    /// </summary>
    public string RequestPath { get; set; } = DefaultRequestPath;

    /// <summary>
    /// Maximum accepted file size in bytes.
    /// </summary>
    public long MaxFileSizeBytes { get; set; } = DefaultMaxFileSizeBytes;

    /// <summary>
    /// Allowed file extensions, including the leading dot.
    /// </summary>
    public string[] AllowedExtensions { get; set; } = [".jpg", ".jpeg", ".png", ".webp"];
}
