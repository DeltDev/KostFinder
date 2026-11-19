using KostFinder.Application.DTOs.Rooms;
using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Kosts;

public record KostDetailResponseDto
{
    public Guid Id { get; init; }
    public Guid? OwnerId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public KostType Type { get; init; }
    public string Address { get; init; } = string.Empty;
    public decimal Latitude { get; init; }
    public decimal Longitude { get; init; }
    public string GmapsUrl { get; init; } = string.Empty;
    public decimal BasePriceMonthly { get; init; }
    public string ContactName { get; init; } = string.Empty;
    public string ContactNumber { get; init; } = string.Empty;
    public PublicationStatus Status { get; init; }
    public bool IsRecommended { get; init; }
    public Guid? CreatedByUserId { get; init; }
    public Guid? UpdatedByUserId { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public string ConcurrencyStamp { get; init; } = string.Empty;
    public IReadOnlyList<KostImageDto> Images { get; init; } = [];
    public IReadOnlyList<KostFacilityItemDto> Facilities { get; init; } = [];
    public IReadOnlyList<KostOfficeDistanceDto> OfficeDistances { get; init; } = [];
    public IReadOnlyList<RoomDetailResponseDto> Rooms { get; init; } = [];
}
