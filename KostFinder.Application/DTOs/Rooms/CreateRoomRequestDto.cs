namespace KostFinder.Application.DTOs.Rooms;

public class CreateRoomRequestDto : RoomUpsertRequestDto
{
    public Guid KostId { get; init; }
}
