using System.Diagnostics.CodeAnalysis;
using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Kosts;

[SuppressMessage("ReSharper", "NotAccessedPositionalProperty.Global")]
public record ManagedKostItemDto(
    Guid Id,
    string Name,
    KostType Type,
    string Address,
    decimal Latitude,
    decimal Longitude,
    decimal BasePriceMonthly,
    string PrimaryThumbnailUrl,
    int AvailableRooms,
    int RoomTypeCount,
    PublicationStatus Status,
    Guid? OwnerId,
    string? OwnerName,
    Guid? OfficeId,
    string OfficeName,
    int? DistanceToOfficeMeters,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    bool IsRecommended
);
