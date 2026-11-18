namespace KostFinder.Application.DTOs.Kosts;

public class KostRecommendationResponseDto
{
    public Guid Id { get; init; }
    public bool IsRecommended { get; init; }
    public Guid? UpdatedByUserId { get; init; }
    public DateTime UpdatedAt { get; init; }
}
