using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Kosts;

public record ManageKostFilterQueryDto(
    string? SearchTerm = null,
    PublicationStatus? Status = null,
    KostType? Type = null,
    bool? IsAssigned = null,
    bool? IsRecommended = null,
    Guid? OfficeId = null,
    string? SortBy = null,
    int PageNumber = 1,
    int PageSize = 100
);
