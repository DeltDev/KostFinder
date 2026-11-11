namespace KostFinder.Application.DTOs.Kosts;

public record KostImageDto
{
    public Guid Id { get; init; }
    public string ImagePath { get; init; } = string.Empty;
    public string ThumbnailPath { get; init; } = string.Empty;
    public string Caption { get; init; } = string.Empty;
    public int DisplayOrder { get; init; }
}
