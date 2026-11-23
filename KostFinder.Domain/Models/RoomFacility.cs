using System.Diagnostics.CodeAnalysis;

namespace KostFinder.Domain.Models;

[SuppressMessage("ReSharper", "PropertyCanBeMadeInitOnly.Global")]
public class RoomFacility
{
    public Guid RoomId { get; set; }
    public int FacilityId { get; set; }

    public Room? Room { get; set; }
    public Facility? Facility { get; set; }
}
