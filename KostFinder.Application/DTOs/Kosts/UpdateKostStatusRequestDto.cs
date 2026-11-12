using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Kosts;

public class UpdateKostStatusRequestDto
{
    public PublicationStatus? Status { get; init; }
}

