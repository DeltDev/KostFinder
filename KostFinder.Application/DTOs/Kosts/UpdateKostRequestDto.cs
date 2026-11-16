using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Kosts;

public record UpdateKostRequestDto(
    Guid? OwnerId = null,
    string Name = "",
    string Description = "",
    KostType Type = KostType.Mixed,
    string Address = "",
    decimal Latitude = 0m,
    decimal Longitude = 0m,
    string GmapsUrl = "",
    string ContactName = "",
    string ContactNumber = "",
    IReadOnlyList<int> FacilityIds = null!,
    IReadOnlyList<CreateKostImageDto> Images = null!,
    string? ConcurrencyStamp = null
);
