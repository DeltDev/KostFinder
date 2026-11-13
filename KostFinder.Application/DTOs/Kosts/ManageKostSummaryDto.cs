namespace KostFinder.Application.DTOs.Kosts;

public record ManageKostSummaryDto(
    int TotalKosts = 0,
    int PublishedCount = 0,
    int DraftCount = 0,
    int ArchivedCount = 0,
    int UnassignedCount = 0,
    int TotalRooms = 0,
    int AvailableRooms = 0
);
