namespace KostFinder.Application.DTOs.Files;

/// <summary>
/// Result of a successful file save.
/// </summary>
/// <param name="Url">Public, relative URL the browser can use to fetch the file.</param>
/// <param name="FileName">Generated file name on disk.</param>
/// <param name="SizeBytes">Number of bytes written.</param>
public sealed record StoredFileDto(string Url, string FileName, long SizeBytes);
