namespace KostFinder.Application.DTOs.Rooms;

public class CreateRoomRequestDto
{
    public string Name { get; init; } = string.Empty;
    public int AvailableRooms { get; init; }
    public decimal PriceMonthly { get; init; }
    public decimal? Length { get; init; }
    public decimal? Width { get; init; }
    public string Description { get; init; } = string.Empty;
    public IReadOnlyList<int> FacilityIds { get; init; } = [];
    public IReadOnlyList<CreateRoomImageDto> Images { get; init; } = [];
}
