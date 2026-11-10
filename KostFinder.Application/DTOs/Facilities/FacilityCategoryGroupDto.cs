namespace KostFinder.Application.DTOs.Facilities;

public class FacilityCategoryGroupDto
{
    public string Category { get; init; } = string.Empty;
    public IReadOnlyList<FacilityDto> Facilities { get; init; } = [];
}