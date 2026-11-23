using System.Diagnostics.CodeAnalysis;
using KostFinder.Domain.Enums;

namespace KostFinder.Domain.Models;

[SuppressMessage("ReSharper", "PropertyCanBeMadeInitOnly.Global")]
public class Facility
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public FacilityCategory Category { get; set; }
    public string IconName { get; set; } = string.Empty;

    public ICollection<KostFacility> KostFacilities { get; set; } = new List<KostFacility>();
    public ICollection<RoomFacility> RoomFacilities { get; set; } = new List<RoomFacility>();
}
