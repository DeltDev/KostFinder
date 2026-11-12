using KostFinder.Application.DTOs.Rooms;

namespace KostFinder.Application.Validators.Rooms;

public class UpdateRoomRequestDtoValidator : RoomUpsertRequestValidator<UpdateRoomRequestDto>
{
    public UpdateRoomRequestDtoValidator()
        : base(allowPermanentImagePaths: true)
    {
    }
}

