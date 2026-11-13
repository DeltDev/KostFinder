using System.Linq.Expressions;
using FluentValidation;
using KostFinder.Application.DTOs.Rooms;

namespace KostFinder.Application.Validators.Rooms;

public abstract class RoomUpsertRequestValidator<T> : AbstractValidator<T>
    where T : RoomUpsertRequestDto
{
    protected RoomUpsertRequestValidator(bool allowPermanentImagePaths = false)
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Room name is required.")
            .MaximumLength(100).WithMessage("Room name must not exceed 100 characters.");

        RuleFor(x => x.AvailableRooms)
            .GreaterThanOrEqualTo(0).WithMessage("Available rooms cannot be negative.");

        RuleFor(x => x.PriceMonthly)
            .GreaterThan(0m).WithMessage("Monthly price must be greater than zero.")
            .PrecisionScale(18, 2, true)
            .WithMessage("Monthly price must have at most 18 digits in total and 2 decimal places.");

        AddDimensionRules(
            x => x.Length!.Value,
            x => x.Length.HasValue,
            nameof(RoomUpsertRequestDto.Length),
            "Room length");

        AddDimensionRules(
            x => x.Width!.Value,
            x => x.Width.HasValue,
            nameof(RoomUpsertRequestDto.Width),
            "Room width");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters.");

        RuleFor(x => x.FacilityIds)
            .NotNull().WithMessage("FacilityIds cannot be null.");

        RuleForEach(x => x.FacilityIds)
            .GreaterThan(0).WithMessage("Each facility ID must be greater than zero.");

        RuleFor(x => x.Images)
            .NotNull().WithMessage("Images cannot be null.");

        RuleForEach(x => x.Images)
            .SetValidator(new CreateRoomImageDtoValidator(allowPermanentImagePaths));
    }

    private void AddDimensionRules(
        Expression<Func<T, decimal>> selector,
        Func<T, bool> hasValue,
        string propertyName,
        string label)
    {
        RuleFor(selector)
            .GreaterThan(0m).WithMessage($"{label} must be greater than zero.")
            .LessThanOrEqualTo(99.99m).WithMessage($"{label} must not exceed 99.99 meters.")
            .PrecisionScale(4, 2, true)
            .WithMessage($"{label} must have at most 4 digits in total and 2 decimal places.")
            .OverridePropertyName(propertyName)
            .When(hasValue);
    }
}

