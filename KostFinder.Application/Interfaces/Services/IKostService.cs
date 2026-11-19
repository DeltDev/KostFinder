using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Kosts;

namespace KostFinder.Application.Interfaces.Services;

public interface IKostService
{
    Task<ServiceResult<KostDetailResponseDto>> CreateAsync(
        CreateKostRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<KostDetailResponseDto>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<PagedResult<KostSummaryDto>>> GetAllAsync(
        KostFilterQueryDto query,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<FeaturedKostsResponseDto>> GetFeaturedAsync(
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<PagedResult<ManagedKostItemDto>>> GetManagedAsync(
        ManageKostFilterQueryDto query,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<ManageKostSummaryDto>> GetManageSummaryAsync(
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<KostDetailResponseDto>> UpdateAsync(
        Guid id,
        UpdateKostRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<KostDetailResponseDto>> UpdateStatusAsync(
        Guid id,
        UpdateKostStatusRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<KostOwnerAssignmentResponseDto>> AssignOwnerAsync(
        Guid id,
        AssignKostOwnerRequestDto request,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<ServiceResult<KostDetailResponseDto>> RestoreAsync(
        Guid id,
        CancellationToken cancellationToken = default
    );

    Task<ServiceResult<KostRecommendationResponseDto>> UpdateHrRecommendationAsync(
        Guid id,
        UpdateKostRecommendationRequestDto request,
        CancellationToken cancellationToken = default
            );
}
