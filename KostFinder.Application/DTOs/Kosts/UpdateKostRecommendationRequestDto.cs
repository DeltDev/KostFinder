namespace KostFinder.Application.DTOs.Kosts;

/// <summary>
///     Recommendation change applied to a kost property.
/// </summary>
public class UpdateKostRecommendationRequestDto
{
    /// <summary>
    ///     New HR recommendation flag. Required. True marks the kost as HR Recommended, false clears
    ///     the badge.
    /// </summary>
    /// <example>true</example>
    public bool? IsRecommended { get; init; }
}
