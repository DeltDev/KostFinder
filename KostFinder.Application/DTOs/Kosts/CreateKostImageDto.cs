namespace KostFinder.Application.DTOs.Kosts;

public class CreateKostImageDto
{
    public string ImagePath { get; init; } = string.Empty;
    public string ThumbnailPath { get; init; } = string.Empty;
    public string Caption { get; init; } = string.Empty;
    public int DisplayOrder { get; init; }
}
