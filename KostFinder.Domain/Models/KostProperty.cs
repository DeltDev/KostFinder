using KostFinder.Domain.Enums;

namespace KostFinder.Domain.Models;

public class KostProperty
{
    public Guid Id { get; set; }
    public Guid? OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public KostType Type { get; set; }
    public string Address { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string? GmapsUrl { get; set; }
    public int DistanceToOfficeMeters { get; set; }
    public decimal BasePriceMonthly { get; set; }
    public bool ElectricityIncluded { get; set; }
    public bool WaterIncluded { get; set; }
    public int TotalRooms { get; set; }
    public int AvailableRooms { get; set; }
    public string ContactWhatsApp { get; set; } = string.Empty;
    public bool IsEmployeeRecommended { get; set; }
    public KostStatus Status { get; set; } = KostStatus.Draft;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<KostImage> Images { get; set; } = new List<KostImage>();
    public ICollection<KostFacility> KostFacilities { get; set; } = new List<KostFacility>();
}
