using System.Diagnostics.CodeAnalysis;

namespace KostFinder.Application.DTOs.Reviews;

/// <summary>
///     A photo attached to a review, including the caption the reviewer gave it.
/// </summary>
[SuppressMessage("ReSharper", "UnusedAutoPropertyAccessor.Global")]
public record ReviewImageDto
{
    public Guid Id { get; init; }
    public string ImagePath { get; init; } = string.Empty;
    public string ThumbnailPath { get; init; } = string.Empty;
    public string Caption { get; init; } = string.Empty;
}
