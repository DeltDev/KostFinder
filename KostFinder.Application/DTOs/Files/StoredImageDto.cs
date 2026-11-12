namespace KostFinder.Application.DTOs.Files;

/// <summary>
/// Bytes of a stored image converted back to WebP for delivery.
/// </summary>
/// <param name="Content">WebP payload ready to be written to the response.</param>
/// <param name="ContentType">MIME type of <paramref name="Content"/>.</param>
public sealed record StoredImageDto(byte[] Content, string ContentType);