using System.Diagnostics.CodeAnalysis;

namespace KostFinder.Domain.Models;

[SuppressMessage("ReSharper", "PropertyCanBeMadeInitOnly.Global")]
public class Review
{
    public Guid Id { get; set; }
    public Guid KostId { get; set; }
    public Guid UserId { get; set; }
    public int Rating { get; set; }
    public int? CleanlinessRating { get; set; }
    public int? SafetyRating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public string? IdempotencyKey { get; set; }

    public KostProperty? Kost { get; set; }
    public ICollection<ReviewImage> Images { get; set; } = new List<ReviewImage>();
}
