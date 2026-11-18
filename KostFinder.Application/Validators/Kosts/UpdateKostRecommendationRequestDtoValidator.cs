using FluentValidation;
using KostFinder.Application.DTOs.Kosts;

namespace KostFinder.Application.Validators.Kosts;

public class UpdateKostRecommendationRequestDtoValidator
    : AbstractValidator<UpdateKostRecommendationRequestDto>
{
    public UpdateKostRecommendationRequestDtoValidator()
    {
        RuleFor(x => x.IsRecommended).NotNull().WithMessage("IsRecommended is required.");
    }
}
