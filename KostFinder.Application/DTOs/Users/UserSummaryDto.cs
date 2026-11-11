namespace KostFinder.Application.DTOs.Users;

public record UserSummaryDto(
    int TotalUsers,
    int UserCount,
    int KostOwnerCount,
    int HumanResourcesCount,
    int AdminCount
);