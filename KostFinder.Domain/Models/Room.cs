using System.Diagnostics.CodeAnalysis;

namespace KostFinder.Domain.Models;

[SuppressMessage("ReSharper", "PropertyCanBeMadeInitOnly.Global")]
public class Room
{
    public Guid Id { get; set; }
    public Guid KostId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int AvailableRooms { get; set; }
    public decimal PriceMonthly { get; set; }
    public decimal? Length { get; set; }
    public decimal? Width { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public KostProperty? Kost { get; set; }
    public ICollection<RoomImage> Images { get; set; } = new List<RoomImage>();
    public ICollection<RoomFacility> RoomFacilities { get; set; } = new List<RoomFacility>();
}
