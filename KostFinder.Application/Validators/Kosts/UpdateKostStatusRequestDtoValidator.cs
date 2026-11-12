using FluentValidation;
using KostFinder.Application.DTOs.Kosts;

namespace KostFinder.Application.Validators.Kosts;

public class UpdateKostStatusRequestDtoValidator : AbstractValidator<UpdateKostStatusRequestDto>
{
    public UpdateKostStatusRequestDtoValidator()
    {
        RuleFor(x => x.Status)
            .NotNull().WithMessage("Status is required.")
            .IsInEnum().WithMessage("Publication status is invalid.");
    }
}

