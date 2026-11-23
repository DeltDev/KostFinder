using System.Diagnostics.CodeAnalysis;

namespace KostFinder.Domain.Models;

[SuppressMessage("ReSharper", "PropertyCanBeMadeInitOnly.Global")]
public class KostOfficeDistance
{
    public Guid KostId { get; set; }
    public Guid OfficeId { get; set; }
    public int DistanceMeters { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public KostProperty? Kost { get; set; }
    public Office? Office { get; set; }
}
