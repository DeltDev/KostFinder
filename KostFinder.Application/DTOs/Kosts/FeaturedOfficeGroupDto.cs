using System.Diagnostics.CodeAnalysis;

namespace KostFinder.Application.DTOs.Kosts;

[SuppressMessage("ReSharper", "UnusedAutoPropertyAccessor.Global")]
public record FeaturedOfficeGroupDto
{
    public Guid OfficeId { get; init; }
    public string OfficeName { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public IReadOnlyList<FeaturedKostDto> Kosts { get; init; } = Array.Empty<FeaturedKostDto>();
}
