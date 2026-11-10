using FluentValidation;
using KostFinder.Application.DTOs.Auth;

namespace KostFinder.Application.Validators.Auth;

public class RevokeTokenRequestDtoValidator : AbstractValidator<RevokeTokenRequestDto>
{
    public RevokeTokenRequestDtoValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("Refresh token is required.");
    }
}

