namespace KostFinder.Application.DTOs.Rooms;

public record RoomDetailResponseDto
{
    public Guid Id { get; init; }
    public Guid KostId { get; init; }
    public string Name { get; init; } = string.Empty;
    public int AvailableRooms { get; init; }
    public decimal PriceMonthly { get; init; }
    public decimal? Length { get; init; }
    public decimal? Width { get; init; }
    public string Description { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public IReadOnlyList<RoomImageDto> Images { get; init; } = [];
    public IReadOnlyList<RoomFacilityItemDto> Facilities { get; init; } = [];
}
