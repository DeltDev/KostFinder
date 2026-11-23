using System.Diagnostics.CodeAnalysis;

namespace KostFinder.Domain.Models;

[SuppressMessage("ReSharper", "PropertyCanBeMadeInitOnly.Global")]
public class RoomImage
{
    public Guid Id { get; set; }
    public Guid RoomId { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public string ThumbnailPath { get; set; } = string.Empty;
    public string Caption { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }

    public Room? Room { get; set; }
}
