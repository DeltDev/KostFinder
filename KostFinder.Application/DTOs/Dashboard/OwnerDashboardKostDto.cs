using System.Diagnostics.CodeAnalysis;
using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Dashboard;

/// <summary>
///     A kost owned by the authenticated Kost Owner, shown in the dashboard preview list.
/// </summary>
[SuppressMessage("ReSharper", "NotAccessedPositionalProperty.Global")]
public record OwnerDashboardKostDto(
    Guid Id = default,
    string Name = "",
    string Address = "",
    PublicationStatus Status = PublicationStatus.Private,
    int AvailableRooms = 0,
    int TotalRooms = 0,
    decimal MonthlyPrice = 0
);
