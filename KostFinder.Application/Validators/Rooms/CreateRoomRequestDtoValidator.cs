using FluentValidation;
using KostFinder.Application.DTOs.Rooms;

namespace KostFinder.Application.Validators.Rooms;

public class CreateRoomRequestDtoValidator : RoomUpsertRequestValidator<CreateRoomRequestDto>
{
    public CreateRoomRequestDtoValidator()
    {
        RuleFor(x => x.KostId)
            .NotEmpty().WithMessage("Kost ID is required.");
    }
}
