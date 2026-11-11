namespace KostFinder.Application.DTOs.Kosts;

public record KostOfficeDistanceDto
{
    public Guid OfficeId { get; init; }
    public string OfficeName { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public int DistanceMeters { get; init; }
    public DateTime? UpdatedAt { get; init; }
}
