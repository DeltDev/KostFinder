namespace KostFinder.Domain.Models;

public class KostImage
{
    public Guid Id { get; set; }
    public Guid KostId { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public string ThumbnailPath { get; set; } = string.Empty;
    public string? Caption { get; set; }
    public bool IsPrimary { get; set; }
    public int DisplayOrder { get; set; }

    public KostProperty? Kost { get; set; }
}
