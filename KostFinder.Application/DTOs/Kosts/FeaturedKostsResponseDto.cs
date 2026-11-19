namespace KostFinder.Application.DTOs.Kosts;

public record FeaturedKostsResponseDto
{
    public IReadOnlyList<FeaturedOfficeGroupDto> Offices { get; init; } =
        Array.Empty<FeaturedOfficeGroupDto>();
}
