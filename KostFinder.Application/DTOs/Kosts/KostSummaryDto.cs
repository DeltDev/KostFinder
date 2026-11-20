using System.Diagnostics.CodeAnalysis;
using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Kosts;

[SuppressMessage("ReSharper", "UnusedAutoPropertyAccessor.Global")]
public record KostSummaryDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public KostType Type { get; init; }
    public string Address { get; init; } = string.Empty;
    public decimal Latitude { get; init; }
    public decimal Longitude { get; init; }
    public decimal BasePriceMonthly { get; init; }
    public string PrimaryThumbnailUrl { get; init; } = string.Empty;
    public int AvailableRooms { get; init; }
    public bool IsAvailable { get; init; }
    public bool IsRecommended { get; init; }
    public Guid? OfficeId { get; init; }
    public string OfficeName { get; init; } = string.Empty;
    public int? DistanceToOfficeMeters { get; init; }
}
