namespace KostFinder.Domain.Models;

public class RoomFacility
{
    public Guid RoomId { get; set; }
    public int FacilityId { get; set; }

    public Room? Room { get; set; }
    public Facility? Facility { get; set; }
}
