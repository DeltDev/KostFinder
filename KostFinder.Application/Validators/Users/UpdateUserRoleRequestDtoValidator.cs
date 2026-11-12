using FluentValidation;
using KostFinder.Application.DTOs.Users;

namespace KostFinder.Application.Validators.Users;

public class UpdateUserRoleRequestDtoValidator : AbstractValidator<UpdateUserRoleRequestDto>
{
    public UpdateUserRoleRequestDtoValidator()
    {
        RuleFor(x => x.Role)
            .IsInEnum().WithMessage("A valid user role must be selected.");
    }
}

