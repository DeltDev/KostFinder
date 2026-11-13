using KostFinder.Application.DTOs.Kosts;

namespace KostFinder.Application.Validators.Kosts;

public class UpdateKostRequestDtoValidator : KostUpsertRequestValidator<UpdateKostRequestDto>
{
    public UpdateKostRequestDtoValidator()
        : base(allowPermanentImagePaths: true)
    {
    }
}
