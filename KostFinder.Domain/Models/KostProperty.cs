using System.Diagnostics.CodeAnalysis;
using KostFinder.Domain.Enums;

namespace KostFinder.Domain.Models;

[SuppressMessage("ReSharper", "PropertyCanBeMadeInitOnly.Global")]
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
    public string GmapsUrl { get; set; } = string.Empty;
    public decimal BasePriceMonthly { get; set; }
    public string ContactName { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public PublicationStatus Status { get; set; } = PublicationStatus.Private;
    public bool IsRecommended { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public Guid? UpdatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string ConcurrencyStamp { get; set; } = string.Empty;

    public ICollection<Room> Rooms { get; set; } = new List<Room>();
    public ICollection<KostImage> Images { get; set; } = new List<KostImage>();
    public ICollection<KostFacility> KostFacilities { get; set; } = new List<KostFacility>();
    public ICollection<KostOfficeDistance> KostOfficeDistances { get; set; } = new List<KostOfficeDistance>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
