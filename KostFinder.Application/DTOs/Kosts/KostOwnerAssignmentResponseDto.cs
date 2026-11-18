namespace KostFinder.Application.DTOs.Kosts;

public record KostOwnerAssignmentResponseDto(
    Guid Id,
    Guid? OwnerId,
    string? OwnerName,
    DateTime? UpdatedAt
);
