using FluentValidation;
using KostFinder.Application.DTOs.Rooms;

namespace KostFinder.Application.Validators.Rooms;

public class UpdateRoomAvailabilityRequestDtoValidator : AbstractValidator<UpdateRoomAvailabilityRequestDto>
{
    public UpdateRoomAvailabilityRequestDtoValidator()
    {
        RuleFor(x => x.AvailableRooms)
            .GreaterThanOrEqualTo(0).WithMessage("Available rooms cannot be negative.");
    }
}

