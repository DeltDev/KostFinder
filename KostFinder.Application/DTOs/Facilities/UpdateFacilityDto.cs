using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Facilities;

public class UpdateFacilityDto
{
    /// <summary>
    ///     Facility display name, unique across the master data.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    ///     Icon identifier the client maps to its icon set, e.g. "air-vent".
    /// </summary>
    public string IconName { get; init; } = string.Empty;

    /// <summary>
    ///     Category the facility belongs to: Room, Shared, Environment or Policy.
    /// </summary>
    public FacilityCategory FacilityCategory { get; init; }
}