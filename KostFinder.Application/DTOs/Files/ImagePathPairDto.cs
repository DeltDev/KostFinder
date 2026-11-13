namespace KostFinder.Application.DTOs.Files;

/// <summary>
/// Represents a full-size room/property image path and its corresponding thumbnail path.
/// </summary>
public sealed record ImagePathPairDto(string ImagePath, string ThumbnailPath);

