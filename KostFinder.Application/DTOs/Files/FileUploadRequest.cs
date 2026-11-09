namespace KostFinder.Application.DTOs.Files;

/// <summary>
/// Content and metadata of a file to persist. The caller owns and disposes <see cref="Content"/>.
/// </summary>
public sealed record FileUploadRequest(
    Stream Content,
    string OriginalFileName,
    string ContentType,
    string Category);
