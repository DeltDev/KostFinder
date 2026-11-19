namespace KostFinder.Application.DTOs.Kosts;

/// <summary>
///     State of a kost property after its HR recommendation flag was changed.
/// </summary>
public class KostRecommendationResponseDto
{
    /// <summary>
    ///     Identifier of the updated kost property.
    /// </summary>
    /// <example>f565e8b4-bc50-4343-aecb-ff9d604c8be4</example>
    public Guid Id { get; init; }

    /// <summary>
    ///     Current HR recommendation flag of the kost.
    /// </summary>
    /// <example>true</example>
    public bool IsRecommended { get; init; }

    /// <summary>
    ///     Identifier of the HR or Admin user who changed the flag.
    /// </summary>
    /// <example>87b7e8a8-34e4-4aaa-8a1c-7afa586ee34e</example>
    public Guid? UpdatedByUserId { get; init; }

    /// <summary>
    ///     UTC timestamp of the change.
    /// </summary>
    /// <example>2026-11-18T06:12:45Z</example>
    public DateTime UpdatedAt { get; init; }
}
