namespace KostFinder.Domain.Enums;

public enum FacilityCategory
{
    Room = 1,  // Private in-room amenities exclusively used by the room tenant
    Shared = 2,  // Shared communal facilities accessible to all kost residents
    Environment = 3, // Facilities related to the property's surroundings and security
    Policy = 4       // Rules and policies established by the property owner
}
