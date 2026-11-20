using System.Diagnostics.CodeAnalysis;

namespace KostFinder.Domain.Models;

[SuppressMessage("ReSharper", "PropertyCanBeMadeInitOnly.Global")]
public class KostFacility
{
    public Guid KostId { get; set; }
    public int FacilityId { get; set; }

    public KostProperty? Kost { get; set; }
    public Facility? Facility { get; set; }
}
