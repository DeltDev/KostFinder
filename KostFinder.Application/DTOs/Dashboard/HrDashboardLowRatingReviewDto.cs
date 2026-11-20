using System.Diagnostics.CodeAnalysis;

namespace KostFinder.Application.DTOs.Dashboard;

/// <summary>
///     A low-rated review that Human Resources should follow up on.
/// </summary>
[SuppressMessage("ReSharper", "NotAccessedPositionalProperty.Global")]
public record HrDashboardLowRatingReviewDto(
    Guid Id = default,
    string ReviewerName = "",
    string KostName = "",
    int Rating = 0,
    string Comment = "",
    DateTime CreatedAt = default
);
