namespace KostFinder.Application.DTOs.Kosts;

public record ManageKostSummaryDto(
    int TotalKosts = 0,
    int PublicCount = 0,
    int PrivateCount = 0,
    int UnassignedCount = 0,
    int TotalRooms = 0,
    int AvailableRooms = 0
);
