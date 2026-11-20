using KostFinder.Application.Common.Models;
using KostFinder.Application.DTOs.Dashboard;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Interfaces.Repositories;

public interface IKostRepository
{
    Task AddAsync(KostProperty kost, CancellationToken cancellationToken = default);
    Task<KostProperty?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<KostProperty?> GetByIdIncludingDeletedAsync(
        Guid id,
        CancellationToken cancellationToken = default
    );
    Task<KostProperty?> GetByIdWithDetailsAsync(
        Guid id,
        CancellationToken cancellationToken = default
    );
    Task<IReadOnlyList<KostCoordinateDto>> GetAllCoordinatesAsync(
        CancellationToken cancellationToken = default
    );
    Task<bool> HasRoomsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResult<KostSummaryDto>> GetPagedAsync(
        KostFilterQueryDto filter,
        CancellationToken cancellationToken = default
    );
    Task<IReadOnlyList<FeaturedOfficeGroupDto>> GetFeaturedAsync(
        CancellationToken cancellationToken = default
    );
    Task<PagedResult<ManagedKostItemDto>> GetManagedPagedAsync(
        ManageKostFilterQueryDto filter,
        Guid? ownerId = null,
        CancellationToken cancellationToken = default
    );
    Task<ManageKostSummaryDto> GetManageSummaryAsync(
        Guid? ownerId = null,
        CancellationToken cancellationToken = default
    );
    Task<int> CountRecommendedAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<HrDashboardRecommendationDto>> GetHrRecommendedAsync(
        int limit,
        CancellationToken cancellationToken = default
    );
    Task<IReadOnlyList<OwnerDashboardKostDto>> GetOwnerDashboardKostsAsync(
        Guid ownerId,
        int limit,
        CancellationToken cancellationToken = default
    );
    Task<bool> UpdateAsync(
        KostProperty kost,
        IReadOnlyCollection<KostOfficeDistance>? recalculatedDistances,
        CancellationToken cancellationToken = default
    );
    Task<bool> UpdateStatusAsync(
        Guid id,
        PublicationStatus status,
        Guid updatedByUserId,
        DateTime updatedAt,
        CancellationToken cancellationToken = default
    );
    Task<bool> AssignOwnerAsync(
        Guid id,
        Guid? ownerId,
        Guid updatedByUserId,
        DateTime updatedAt,
        CancellationToken cancellationToken = default
    );
    Task<bool> DeleteAsync(
        Guid id,
        Guid updatedByUserId,
        DateTime deletedAt,
        CancellationToken cancellationToken = default
    );
    Task<bool> RestoreAsync(
        Guid id,
        Guid updatedByUserId,
        DateTime restoredAt,
        IReadOnlyCollection<KostOfficeDistance>? recalculatedDistances = null,
        CancellationToken cancellationToken = default
    );

    Task<bool> UpdateHrRecommendationAsync(
        Guid id,
        bool isRecommended,
        Guid updatedByUserId,
        DateTime updatedAt,
        CancellationToken cancellationToken = default
        );
}
