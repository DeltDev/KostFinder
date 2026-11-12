namespace KostFinder.Application.DTOs.Facilities;

public class UpdateFacilityDtoResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string FacilityCategory { get; init; } = string.Empty;
    public string IconName { get; init; } = string.Empty;
    
}