using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Kosts;

public class CreateKostRequestDto
{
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
    public PublicationStatus Status { get; init; } = PublicationStatus.Draft;
    public IReadOnlyList<int> FacilityIds { get; init; } = [];
    public IReadOnlyList<CreateKostImageDto> Images { get; init; } = [];
}
