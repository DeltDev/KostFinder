using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Kosts;

public record KostFacilityItemDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public FacilityCategory Category { get; init; }
    public string IconName { get; init; } = string.Empty;
}
