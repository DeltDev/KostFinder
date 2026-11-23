using AutoMapper;
using FluentValidation;
using KostFinder.Application.Common.Exceptions;
using KostFinder.Application.Common.Helpers;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Files;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Services;

public class KostService(
    IValidator<CreateKostRequestDto> createValidator,
    IValidator<UpdateKostRequestDto> updateValidator,
    IValidator<UpdateKostStatusRequestDto> updateStatusValidator,
    IValidator<UpdateKostRecommendationRequestDto> updateRecommendationValidator,
    IValidator<AssignKostOwnerRequestDto> assignOwnerValidator,
    IValidator<KostFilterQueryDto> filterValidator,
    IValidator<ManageKostFilterQueryDto> manageFilterValidator,
    IKostRepository kostRepository,
    IFacilityRepository facilityRepository,
    IOfficeRepository officeRepository,
    IUserRepository userRepository,
    ICurrentUserService currentUserService,
    IFileStorageService fileStorageService,
    IMapper mapper
) : IKostService
{
    private const string KostImageStorageCategory = "kosts";

    public async Task<ServiceResult<KostDetailResponseDto>> CreateAsync(
        CreateKostRequestDto request,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(request);

        var validationResult = await createValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            return ServiceResult<KostDetailResponseDto>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct()
            );

        var callerAccess = ValidateCaller(
            "Authentication is required to create a kost property.",
            "You do not have permission to create a kost property."
        );
        if (!callerAccess.IsSuccess)
            return ServiceResult<KostDetailResponseDto>.Failure(
                callerAccess.Message ?? "Operation failed.",
                callerAccess.ErrorType,
                callerAccess.Errors
            );

        var (currentUserId, isPrivileged) = callerAccess.Data;

        var ownerResolution = await ResolveOwnerIdAsync(
            request.OwnerId,
            currentUserId,
            isPrivileged,
            cancellationToken
        );
        if (!ownerResolution.IsSuccess)
            return ServiceResult<KostDetailResponseDto>.Failure(
                ownerResolution.Message ?? "Operation failed.",
                ownerResolution.ErrorType,
                ownerResolution.Errors
            );

        var distinctFacilityIds = request.FacilityIds.Distinct().ToList();
        var facilityValidation = await LoadValidatedFacilitiesAsync(
            distinctFacilityIds,
            cancellationToken
        );
        if (!facilityValidation.IsSuccess)
            return ServiceResult<KostDetailResponseDto>.Failure(
                facilityValidation.Message ?? "Operation failed.",
                facilityValidation.ErrorType,
                facilityValidation.Errors
            );

        var imagePromotion = await PromoteKostImagesAsync(request.Images, cancellationToken);
        if (!imagePromotion.IsSuccess)
            return ServiceResult<KostDetailResponseDto>.Failure(
                imagePromotion.Message ?? "Operation failed.",
                imagePromotion.ErrorType,
                imagePromotion.Errors
            );

        IReadOnlyList<Office> activeOffices;
        KostProperty kost;
        try
        {
            activeOffices = await officeRepository.GetActiveAsync(cancellationToken);

            var now = DateTime.UtcNow;

            kost = mapper.Map<KostProperty>(request);
            kost.Id = Guid.NewGuid();
            kost.OwnerId = ownerResolution.Data;
            kost.BasePriceMonthly = 0m;
            kost.Status = PublicationStatus.Private;
            kost.CreatedByUserId = currentUserId;
            kost.CreatedAt = now;
            kost.UpdatedAt = null;

            PopulateImagesAndFacilities(kost, imagePromotion.Data!, distinctFacilityIds);

            foreach (
                var distance in KostOfficeDistanceHelper.BuildForKost(
                    kost.Id,
                    kost.Latitude,
                    kost.Longitude,
                    activeOffices,
                    now
                )
            )
                kost.KostOfficeDistances.Add(distance);

            await kostRepository.AddAsync(kost, cancellationToken);
        }
        catch
        {
            // Everything after promotion and before the insert must be undone on failure.
            await RestoreKostImagesAsync(imagePromotion.Data!);
            throw;
        }

        var officeById = activeOffices.ToDictionary(o => o.Id);
        var mappedFacilities = mapper.Map<IReadOnlyList<KostFacilityItemDto>>(
            facilityValidation.Data!
        );
        var mappedDistances = kost
            .KostOfficeDistances.OrderBy(d => d.DistanceMeters)
            .Select(d =>
            {
                officeById.TryGetValue(d.OfficeId, out var office);
                return new KostOfficeDistanceDto
                {
                    OfficeId = d.OfficeId,
                    OfficeName = office?.Name ?? string.Empty,
                    City = office?.City ?? string.Empty,
                    DistanceMeters = d.DistanceMeters,
                    UpdatedAt = d.UpdatedAt
                };
            })
            .ToList();

        var response = mapper.Map<KostDetailResponseDto>(kost) with
        {
            Facilities = mappedFacilities,
            OfficeDistances = mappedDistances
        };

        return ServiceResult<KostDetailResponseDto>.Success(
            response,
            "Kost property created successfully."
        );
    }

    public async Task<ServiceResult<KostDetailResponseDto>> UpdateAsync(
        Guid id,
        UpdateKostRequestDto request,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(request);

        if (id == Guid.Empty)
            return ServiceResult<KostDetailResponseDto>.Failure(
                "Kost ID is required.",
                ServiceErrorType.Validation
            );

        var validationResult = await updateValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            return ServiceResult<KostDetailResponseDto>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct()
            );

        var callerAccess = ValidateCaller(
            "Authentication is required to update a kost property.",
            "You do not have permission to update a kost property."
        );
        if (!callerAccess.IsSuccess)
            return ServiceResult<KostDetailResponseDto>.Failure(
                callerAccess.Message ?? "Operation failed.",
                callerAccess.ErrorType,
                callerAccess.Errors
            );

        var (currentUserId, isPrivileged) = callerAccess.Data;

        var existingKost = await kostRepository.GetByIdAsync(id, cancellationToken);
        if (existingKost is null)
            return ServiceResult<KostDetailResponseDto>.Failure(
                $"Kost property '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        if (!isPrivileged && existingKost.OwnerId != currentUserId)
            return ServiceResult<KostDetailResponseDto>.Failure(
                "You do not have permission to update this kost property.",
                ServiceErrorType.Forbidden
            );

        if (
            !string.IsNullOrEmpty(request.ConcurrencyStamp)
            && !string.Equals(
                existingKost.ConcurrencyStamp,
                request.ConcurrencyStamp,
                StringComparison.Ordinal
            )
        )
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                "The kost property was modified by another user. Please reload and try again.",
                ServiceErrorType.Conflict
            );
        }

        var ownerResolution = await ResolveOwnerIdAsync(
            request.OwnerId,
            currentUserId,
            isPrivileged,
            cancellationToken
        );
        if (!ownerResolution.IsSuccess)
            return ServiceResult<KostDetailResponseDto>.Failure(
                ownerResolution.Message ?? "Operation failed.",
                ownerResolution.ErrorType,
                ownerResolution.Errors
            );

        var distinctFacilityIds = request.FacilityIds.Distinct().ToList();
        var facilityValidation = await LoadValidatedFacilitiesAsync(
            distinctFacilityIds,
            cancellationToken
        );
        if (!facilityValidation.IsSuccess)
            return ServiceResult<KostDetailResponseDto>.Failure(
                facilityValidation.Message ?? "Operation failed.",
                facilityValidation.ErrorType,
                facilityValidation.Errors
            );

        var imagePromotion = await PromoteKostImagesAsync(request.Images, cancellationToken);
        if (!imagePromotion.IsSuccess)
            return ServiceResult<KostDetailResponseDto>.Failure(
                imagePromotion.Message ?? "Operation failed.",
                imagePromotion.ErrorType,
                imagePromotion.Errors
            );

        var now = DateTime.UtcNow;
        var coordinatesChanged =
            existingKost.Latitude != request.Latitude
            || existingKost.Longitude != request.Longitude;

        IReadOnlyList<KostOfficeDistance>? recalculatedDistances = null;
        bool updated;
        var persisted = false;
        try
        {
            if (coordinatesChanged)
            {
                var activeOffices = await officeRepository.GetActiveAsync(cancellationToken);
                recalculatedDistances = KostOfficeDistanceHelper.BuildForKost(
                    id,
                    request.Latitude,
                    request.Longitude,
                    activeOffices,
                    now
                );
            }

            var updatedKost = mapper.Map<KostProperty>(request);
            updatedKost.Id = id;
            updatedKost.OwnerId = ownerResolution.Data;
            updatedKost.UpdatedByUserId = currentUserId;
            updatedKost.UpdatedAt = now;
            updatedKost.ConcurrencyStamp = request.ConcurrencyStamp ?? string.Empty;
            PopulateImagesAndFacilities(updatedKost, imagePromotion.Data!, distinctFacilityIds);

            updated = await kostRepository.UpdateAsync(
                updatedKost,
                recalculatedDistances,
                cancellationToken
            );
            persisted = updated;
        }
        catch (ConcurrencyConflictException ex)
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                ex.Message,
                ServiceErrorType.Conflict
            );
        }
        catch (InvalidOperationException ex)
            when (ex.Message.Contains("concurrency", StringComparison.OrdinalIgnoreCase))
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                "The kost property was modified by another user. Please reload and try again.",
                ServiceErrorType.Conflict
            );
        }
        catch (UnauthorizedAccessException ex)
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                ex.Message,
                ServiceErrorType.Forbidden
            );
        }
        finally
        {
            if (!persisted)
            {
                // The update did not reach the database, so the promoted files belong back in temp staging.
                await RestoreKostImagesAsync(imagePromotion.Data!);
            }
        }

        if (!updated)
            return ServiceResult<KostDetailResponseDto>.Failure(
                $"Kost property '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        var hydratedKost = await kostRepository.GetByIdWithDetailsAsync(id, cancellationToken);
        if (hydratedKost is null)
            return ServiceResult<KostDetailResponseDto>.Failure(
                $"Kost property '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        var response = mapper.Map<KostDetailResponseDto>(hydratedKost);
        return ServiceResult<KostDetailResponseDto>.Success(
            response,
            "Kost property updated successfully."
        );
    }

    public async Task<ServiceResult<KostDetailResponseDto>> UpdateStatusAsync(
        Guid id,
        UpdateKostStatusRequestDto request,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(request);

        if (id == Guid.Empty)
            return ServiceResult<KostDetailResponseDto>.Failure(
                "Kost ID is required.",
                ServiceErrorType.Validation
            );

        var validationResult = await updateStatusValidator.ValidateAsync(
            request,
            cancellationToken
        );
        if (!validationResult.IsValid)
            return ServiceResult<KostDetailResponseDto>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct()
            );

        var callerAccess = ValidateCaller(
            "Authentication is required to update a kost property status.",
            "You do not have permission to update a kost property status."
        );
        if (!callerAccess.IsSuccess)
            return ServiceResult<KostDetailResponseDto>.Failure(
                callerAccess.Message ?? "Operation failed.",
                callerAccess.ErrorType,
                callerAccess.Errors
            );

        var (currentUserId, isPrivileged) = callerAccess.Data;

        var existingKost = await kostRepository.GetByIdAsync(id, cancellationToken);
        if (existingKost is null)
            return ServiceResult<KostDetailResponseDto>.Failure(
                $"Kost property '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        if (!isPrivileged && existingKost.OwnerId != currentUserId)
            return ServiceResult<KostDetailResponseDto>.Failure(
                "You do not have permission to update the status of this kost property.",
                ServiceErrorType.Forbidden
            );

        var targetStatus = request.Status!.Value;
        if (
            targetStatus == PublicationStatus.Public
            && !await kostRepository.HasRoomsAsync(id, cancellationToken)
        )
            return ServiceResult<KostDetailResponseDto>.Failure(
                "Cannot publish a kost property without at least one room.",
                ServiceErrorType.Validation
            );

        bool updated;
        try
        {
            updated = await kostRepository.UpdateStatusAsync(
                id,
                targetStatus,
                currentUserId,
                DateTime.UtcNow,
                cancellationToken
            );
        }
        catch (ConcurrencyConflictException ex)
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                ex.Message,
                ServiceErrorType.Conflict
            );
        }
        catch (InvalidOperationException ex)
            when (ex.Message.Contains("concurrency", StringComparison.OrdinalIgnoreCase))
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                "The kost property was modified by another user. Please reload and try again.",
                ServiceErrorType.Conflict
            );
        }
        catch (UnauthorizedAccessException ex)
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                ex.Message,
                ServiceErrorType.Forbidden
            );
        }

        if (!updated)
            return ServiceResult<KostDetailResponseDto>.Failure(
                $"Kost property '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        var hydratedKost = await kostRepository.GetByIdWithDetailsAsync(id, cancellationToken);
        if (hydratedKost is null)
            return ServiceResult<KostDetailResponseDto>.Failure(
                $"Kost property '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        return ServiceResult<KostDetailResponseDto>.Success(
            mapper.Map<KostDetailResponseDto>(hydratedKost),
            "Kost property status updated successfully."
        );
    }

    public async Task<ServiceResult<KostOwnerAssignmentResponseDto>> AssignOwnerAsync(
        Guid id,
        AssignKostOwnerRequestDto request,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(request);

        if (id == Guid.Empty)
            return ServiceResult<KostOwnerAssignmentResponseDto>.Failure(
                "Kost ID is required.",
                ServiceErrorType.Validation
            );

        var validationResult = await assignOwnerValidator.ValidateAsync(
            request,
            cancellationToken
        );
        if (!validationResult.IsValid)
            return ServiceResult<KostOwnerAssignmentResponseDto>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct()
            );

        if (!currentUserService.IsAuthenticated || currentUserService.UserId is null)
            return ServiceResult<KostOwnerAssignmentResponseDto>.Failure(
                "Authentication is required to assign a kost owner.",
                ServiceErrorType.Unauthorized
            );

        if (!IsPrivilegedCaller())
            return ServiceResult<KostOwnerAssignmentResponseDto>.Failure(
                "You do not have permission to assign a kost owner.",
                ServiceErrorType.Forbidden
            );

        var currentUserId = currentUserService.UserId.Value;

        var existingKost = await kostRepository.GetByIdAsync(id, cancellationToken);
        if (existingKost is null)
            return ServiceResult<KostOwnerAssignmentResponseDto>.Failure(
                $"Kost property '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        if (request.OwnerId.HasValue)
        {
            var ownerExists = await userRepository.ExistsByIdAsync(
                request.OwnerId.Value,
                cancellationToken
            );
            if (!ownerExists)
                return ServiceResult<KostOwnerAssignmentResponseDto>.Failure(
                    $"Owner user '{request.OwnerId.Value}' was not found.",
                    ServiceErrorType.NotFound
                );

            var ownerHasRole = await userRepository.ExistsInRoleAsync(
                request.OwnerId.Value,
                UserRole.KostOwner,
                cancellationToken
            );
            if (!ownerHasRole)
                return ServiceResult<KostOwnerAssignmentResponseDto>.Failure(
                    $"User '{request.OwnerId.Value}' is not a Kost Owner.",
                    ServiceErrorType.Validation
                );
        }

        bool updated;
        try
        {
            updated = await kostRepository.AssignOwnerAsync(
                id,
                request.OwnerId,
                currentUserId,
                DateTime.UtcNow,
                cancellationToken
            );
        }
        catch (ConcurrencyConflictException ex)
        {
            return ServiceResult<KostOwnerAssignmentResponseDto>.Failure(
                ex.Message,
                ServiceErrorType.Conflict
            );
        }

        if (!updated)
            return ServiceResult<KostOwnerAssignmentResponseDto>.Failure(
                $"Kost property '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        var assignedKost = await kostRepository.GetByIdAsync(id, cancellationToken);
        if (assignedKost is null)
            return ServiceResult<KostOwnerAssignmentResponseDto>.Failure(
                $"Kost property '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        string? ownerName = null;
        if (assignedKost.OwnerId.HasValue)
            ownerName = await userRepository.GetFullNameByIdAsync(
                assignedKost.OwnerId.Value,
                cancellationToken
            );

        return ServiceResult<KostOwnerAssignmentResponseDto>.Success(
            new KostOwnerAssignmentResponseDto(
                assignedKost.Id,
                assignedKost.OwnerId,
                ownerName,
                assignedKost.UpdatedAt
            ),
            request.OwnerId.HasValue
                ? "Kost owner assigned successfully."
                : "Kost owner unassigned successfully."
        );
    }

    public async Task<ServiceResult<bool>> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        if (id == Guid.Empty)
            return ServiceResult<bool>.Failure("Kost ID is required.", ServiceErrorType.Validation);

        var callerAccess = ValidateCaller(
            "Authentication is required to delete a kost property.",
            "You do not have permission to delete a kost property."
        );
        if (!callerAccess.IsSuccess)
            return ServiceResult<bool>.Failure(
                callerAccess.Message ?? "Operation failed.",
                callerAccess.ErrorType,
                callerAccess.Errors
            );

        var (currentUserId, isPrivileged) = callerAccess.Data;

        var existingKost = await kostRepository.GetByIdAsync(id, cancellationToken);
        if (existingKost is null)
            return ServiceResult<bool>.Failure(
                $"Kost property '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        if (!isPrivileged && existingKost.OwnerId != currentUserId)
            return ServiceResult<bool>.Failure(
                "You do not have permission to delete this kost property.",
                ServiceErrorType.Forbidden
            );

        var deleted = await kostRepository.DeleteAsync(
            id,
            currentUserId,
            DateTime.UtcNow,
            cancellationToken
        );
        if (!deleted)
            return ServiceResult<bool>.Failure(
                $"Kost property '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        return ServiceResult<bool>.Success(true, "Kost property deleted successfully.");
    }

    public async Task<ServiceResult<KostDetailResponseDto>> RestoreAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        if (id == Guid.Empty)
            return ServiceResult<KostDetailResponseDto>.Failure(
                "Kost ID is required.",
                ServiceErrorType.Validation
            );

        var callerAccess = ValidateCaller(
            "Authentication is required to restore a kost property.",
            "You do not have permission to restore a kost property."
        );
        if (!callerAccess.IsSuccess)
            return ServiceResult<KostDetailResponseDto>.Failure(
                callerAccess.Message ?? "Operation failed.",
                callerAccess.ErrorType,
                callerAccess.Errors
            );

        var (currentUserId, isPrivileged) = callerAccess.Data;

        var existingKost = await kostRepository.GetByIdIncludingDeletedAsync(id, cancellationToken);
        if (existingKost is null)
            return ServiceResult<KostDetailResponseDto>.Failure(
                $"Kost property '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        if (existingKost.DeletedAt is null)
            return ServiceResult<KostDetailResponseDto>.Failure(
                $"Kost property '{id}' is not deleted.",
                ServiceErrorType.Conflict
            );

        if (!isPrivileged && existingKost.OwnerId != currentUserId)
            return ServiceResult<KostDetailResponseDto>.Failure(
                "You do not have permission to restore this kost property.",
                ServiceErrorType.Forbidden
            );

        var now = DateTime.UtcNow;
        var activeOffices = await officeRepository.GetActiveAsync(cancellationToken);
        var recalculatedDistances = KostOfficeDistanceHelper.BuildForKost(
            id,
            existingKost.Latitude,
            existingKost.Longitude,
            activeOffices,
            now
        );

        var restored = await kostRepository.RestoreAsync(
            id,
            currentUserId,
            now,
            recalculatedDistances,
            cancellationToken
        );
        if (!restored)
            return ServiceResult<KostDetailResponseDto>.Failure(
                $"Kost property '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        var hydratedKost = await kostRepository.GetByIdWithDetailsAsync(id, cancellationToken);
        if (hydratedKost is null)
            return ServiceResult<KostDetailResponseDto>.Failure(
                $"Kost property '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        return ServiceResult<KostDetailResponseDto>.Success(
            mapper.Map<KostDetailResponseDto>(hydratedKost),
            "Kost property restored successfully."
        );
    }

    public async Task<ServiceResult<KostRecommendationResponseDto>> UpdateHrRecommendationAsync(
        Guid id,
        UpdateKostRecommendationRequestDto request,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(request);

        if (id == Guid.Empty)
            return ServiceResult<KostRecommendationResponseDto>.Failure(
                "Kost ID is required.",
                ServiceErrorType.Validation
            );

        var validationResult = await updateRecommendationValidator.ValidateAsync(
            request,
            cancellationToken
        );
        if (!validationResult.IsValid)
            return ServiceResult<KostRecommendationResponseDto>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct()
            );

        if (!currentUserService.IsAuthenticated || currentUserService.UserId is null)
            return ServiceResult<KostRecommendationResponseDto>.Failure(
                "Authentication is required to update a kost recommendation.",
                ServiceErrorType.Unauthorized
            );

        if (!IsPrivilegedCaller())
            return ServiceResult<KostRecommendationResponseDto>.Failure(
                "You do not have permission to update a kost recommendation.",
                ServiceErrorType.Forbidden
            );

        var currentUserId = currentUserService.UserId.Value;
        var isRecommended = request.IsRecommended!.Value;
        var now = DateTime.UtcNow;

        bool updated;
        try
        {
            updated = await kostRepository.UpdateHrRecommendationAsync(
                id,
                isRecommended,
                currentUserId,
                now,
                cancellationToken
            );
        }
        catch (ConcurrencyConflictException ex)
        {
            return ServiceResult<KostRecommendationResponseDto>.Failure(
                ex.Message,
                ServiceErrorType.Conflict
            );
        }

        if (!updated)
            return ServiceResult<KostRecommendationResponseDto>.Failure(
                $"Kost property '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        return ServiceResult<KostRecommendationResponseDto>.Success(
            new KostRecommendationResponseDto
            {
                Id = id,
                IsRecommended = isRecommended,
                UpdatedByUserId = currentUserId,
                UpdatedAt = now
            },
            "Kost recommendation updated successfully."
        );
    }

    public async Task<ServiceResult<KostDetailResponseDto>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        if (id == Guid.Empty)
            return ServiceResult<KostDetailResponseDto>.Failure(
                "Kost ID is required.",
                ServiceErrorType.Validation
            );

        var kost = await kostRepository.GetByIdWithDetailsAsync(id, cancellationToken);
        if (kost is null || !KostVisibilityHelper.CanView(kost, currentUserService))
            return ServiceResult<KostDetailResponseDto>.Failure(
                $"Kost property '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        var response = mapper.Map<KostDetailResponseDto>(kost);
        return ServiceResult<KostDetailResponseDto>.Success(response);
    }

    public async Task<ServiceResult<PagedResult<KostSummaryDto>>> GetAllAsync(
        KostFilterQueryDto query,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(query);

        var validationResult = await filterValidator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
            return ServiceResult<PagedResult<KostSummaryDto>>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct()
            );

        var sortBy = string.IsNullOrWhiteSpace(query.SortBy)
            ? "distance"
            : query.SortBy.Trim().ToLowerInvariant();

        var sortDirection = string.IsNullOrWhiteSpace(query.SortDirection)
            ? sortBy == "newest"
                ? "desc"
                : "asc"
            : query.SortDirection.Trim().ToLowerInvariant();

        var normalizedQuery = new KostFilterQueryDto
        {
            SearchTerm = string.IsNullOrWhiteSpace(query.SearchTerm)
                ? null
                : query.SearchTerm.Trim(),
            Type = query.Type,
            MinPrice = query.MinPrice,
            MaxPrice = query.MaxPrice,
            MaxDistanceKm = query.MaxDistanceKm,
            OfficeId = query.OfficeId,
            FacilityIds = string.IsNullOrWhiteSpace(query.FacilityIds)
                ? null
                : query.FacilityIds.Trim(),
            AvailableOnly = query.AvailableOnly,
            SortBy = sortBy,
            SortDirection = sortDirection,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };

        var result = await kostRepository.GetPagedAsync(normalizedQuery, cancellationToken);
        return ServiceResult<PagedResult<KostSummaryDto>>.Success(result);
    }

    public async Task<ServiceResult<FeaturedKostsResponseDto>> GetFeaturedAsync(
        CancellationToken cancellationToken = default
    )
    {
        var groups = await kostRepository.GetFeaturedAsync(cancellationToken);
        return ServiceResult<FeaturedKostsResponseDto>.Success(
            new FeaturedKostsResponseDto { Offices = groups }
        );
    }

    public async Task<ServiceResult<PagedResult<ManagedKostItemDto>>> GetManagedAsync(
        ManageKostFilterQueryDto query,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(query);

        var validationResult = await manageFilterValidator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
            return ServiceResult<PagedResult<ManagedKostItemDto>>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct()
            );

        var callerAccess = ValidateCaller(
            "Authentication is required to view managed kost properties.",
            "You do not have permission to view managed kost properties."
        );
        if (!callerAccess.IsSuccess)
            return ServiceResult<PagedResult<ManagedKostItemDto>>.Failure(
                callerAccess.Message ?? "Operation failed.",
                callerAccess.ErrorType,
                callerAccess.Errors
            );

        var (currentUserId, isPrivileged) = callerAccess.Data;
        var ownerId = isPrivileged ? null : (Guid?)currentUserId;

        var normalizedQuery = query with
        {
            SearchTerm = string.IsNullOrWhiteSpace(query.SearchTerm)
                ? null
                : query.SearchTerm.Trim(),
            SortBy = string.IsNullOrWhiteSpace(query.SortBy)
                ? "newest"
                : query.SortBy.Trim().ToLowerInvariant()
        };

        var result = await kostRepository.GetManagedPagedAsync(
            normalizedQuery,
            ownerId,
            cancellationToken
        );
        return ServiceResult<PagedResult<ManagedKostItemDto>>.Success(result);
    }

    public async Task<ServiceResult<ManageKostSummaryDto>> GetManageSummaryAsync(
        CancellationToken cancellationToken = default
    )
    {
        var callerAccess = ValidateCaller(
            "Authentication is required to view manage summary.",
            "You do not have permission to view manage summary."
        );
        if (!callerAccess.IsSuccess)
            return ServiceResult<ManageKostSummaryDto>.Failure(
                callerAccess.Message ?? "Operation failed.",
                callerAccess.ErrorType,
                callerAccess.Errors
            );

        var (currentUserId, isPrivileged) = callerAccess.Data;
        var ownerId = isPrivileged ? null : (Guid?)currentUserId;

        var summary = await kostRepository.GetManageSummaryAsync(ownerId, cancellationToken);
        return ServiceResult<ManageKostSummaryDto>.Success(summary);
    }

    private ServiceResult<(Guid UserId, bool IsPrivileged)> ValidateCaller(
        string unauthenticatedMessage,
        string forbiddenRoleMessage
    )
    {
        if (!currentUserService.IsAuthenticated || currentUserService.UserId is null)
            return ServiceResult<(Guid UserId, bool IsPrivileged)>.Failure(
                unauthenticatedMessage,
                ServiceErrorType.Unauthorized
            );

        var isPrivileged = IsPrivilegedCaller();
        if (!isPrivileged && !currentUserService.IsInRole(nameof(UserRole.KostOwner)))
            return ServiceResult<(Guid UserId, bool IsPrivileged)>.Failure(
                forbiddenRoleMessage,
                ServiceErrorType.Forbidden
            );

        return ServiceResult<(Guid UserId, bool IsPrivileged)>.Success(
            (currentUserService.UserId.Value, isPrivileged)
        );
    }

    private bool IsPrivilegedCaller()
    {
        return currentUserService.IsInRole(nameof(UserRole.Admin))
            || currentUserService.IsInRole(nameof(UserRole.HumanResources));
    }

    private async Task<ServiceResult<Guid?>> ResolveOwnerIdAsync(
        Guid? requestedOwnerId,
        Guid currentUserId,
        bool isPrivileged,
        CancellationToken cancellationToken
    )
    {
        if (!isPrivileged)
        {
            if (requestedOwnerId.HasValue && requestedOwnerId.Value != currentUserId)
                return ServiceResult<Guid?>.Failure(
                    "Kost owners cannot assign another owner to a kost property.",
                    ServiceErrorType.Forbidden
                );

            return ServiceResult<Guid?>.Success(currentUserId);
        }

        if (!requestedOwnerId.HasValue)
            return ServiceResult<Guid?>.Success(null);

        var ownerExists = await userRepository.ExistsByIdAsync(
            requestedOwnerId.Value,
            cancellationToken
        );
        if (!ownerExists)
            return ServiceResult<Guid?>.Failure(
                $"Owner user '{requestedOwnerId.Value}' was not found.",
                ServiceErrorType.NotFound
            );

        return ServiceResult<Guid?>.Success(requestedOwnerId.Value);
    }

    private async Task<ServiceResult<IReadOnlyList<Facility>>> LoadValidatedFacilitiesAsync(
        IReadOnlyList<int> distinctFacilityIds,
        CancellationToken cancellationToken
    )
    {
        if (distinctFacilityIds.Count == 0)
            return ServiceResult<IReadOnlyList<Facility>>.Success([]);

        var facilities = await facilityRepository.GetByIdsAsync(
            distinctFacilityIds,
            cancellationToken
        );
        var foundIds = facilities.Select(f => f.Id).ToHashSet();
        var missingIds = distinctFacilityIds.Where(id => !foundIds.Contains(id)).ToList();

        if (missingIds.Count > 0)
            return ServiceResult<IReadOnlyList<Facility>>.Failure(
                $"Facility ID(s) not found: {string.Join(", ", missingIds)}.",
                ServiceErrorType.Validation
            );

        var invalidRoomFacilities = facilities
            .Where(f => f.Category == FacilityCategory.Room)
            .Select(f => $"{f.Id} ({f.Name})")
            .ToList();

        if (invalidRoomFacilities.Count > 0)
            return ServiceResult<IReadOnlyList<Facility>>.Failure(
                $"Room-category facilities cannot be assigned at the kost level: {string.Join(", ", invalidRoomFacilities)}.",
                ServiceErrorType.Validation
            );

        return ServiceResult<IReadOnlyList<Facility>>.Success(facilities);
    }

    private Task RestoreKostImagesAsync(IReadOnlyList<CreateKostImageDto> images)
    {
        return ImagePromotionHelper.RestoreAsync(
            fileStorageService,
            KostImageStorageCategory,
            images,
            i => new ImagePathPairDto(i.ImagePath, i.ThumbnailPath)
        );
    }

    private Task<ServiceResult<IReadOnlyList<CreateKostImageDto>>> PromoteKostImagesAsync(
        IReadOnlyList<CreateKostImageDto> images,
        CancellationToken cancellationToken
    )
    {
        return ImagePromotionHelper.PromoteAsync(
            fileStorageService,
            KostImageStorageCategory,
            images,
            i => new ImagePathPairDto(i.ImagePath.Trim(), i.ThumbnailPath.Trim()),
            (dto, promoted) =>
                new CreateKostImageDto
                {
                    ImagePath = promoted.ImagePath,
                    ThumbnailPath = promoted.ThumbnailPath,
                    Caption = dto.Caption,
                    DisplayOrder = dto.DisplayOrder
                },
            cancellationToken
        );
    }

    private void PopulateImagesAndFacilities(
        KostProperty kost,
        IReadOnlyList<CreateKostImageDto> images,
        IReadOnlyList<int> distinctFacilityIds
    )
    {
        foreach (var imageDto in images)
        {
            var image = mapper.Map<KostImage>(imageDto);
            image.Id = Guid.NewGuid();
            image.KostId = kost.Id;
            kost.Images.Add(image);
        }

        foreach (var facilityId in distinctFacilityIds)
        {
            kost.KostFacilities.Add(new KostFacility { KostId = kost.Id, FacilityId = facilityId });
        }
    }
}
