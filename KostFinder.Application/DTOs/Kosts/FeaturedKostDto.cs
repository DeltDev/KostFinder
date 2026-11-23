using System.Diagnostics.CodeAnalysis;
using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Kosts;

[SuppressMessage("ReSharper", "UnusedAutoPropertyAccessor.Global")]
public record FeaturedKostDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public KostType Type { get; init; }
    public string Address { get; init; } = string.Empty;
    public string PrimaryThumbnailUrl { get; init; } = string.Empty;
    public int DistanceToOfficeMeters { get; init; }
    public decimal BasePriceMonthly { get; init; }
    public int AvailableRooms { get; init; }
    public IReadOnlyList<string> Facilities { get; init; } = Array.Empty<string>();
    public string? ContactNumber { get; init; }
}
