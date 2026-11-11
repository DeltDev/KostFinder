using AutoMapper;
using FluentValidation;
using KostFinder.Application.Common.Helpers;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Services;

public class KostService(
    IValidator<CreateKostRequestDto> createValidator,
    IValidator<UpdateKostRequestDto> updateValidator,
    IValidator<KostFilterQueryDto> filterValidator,
    IKostRepository kostRepository,
    IFacilityRepository facilityRepository,
    IOfficeRepository officeRepository,
    IUserLookupRepository userLookupRepository,
    ICurrentUserService currentUserService,
    IMapper mapper
) : IKostService
{
    public async Task<ServiceResult<KostDetailResponseDto>> CreateAsync(
        CreateKostRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var validationResult = await createValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct(),
                "Validation failed.",
                ServiceErrorType.Validation);
        }

        if (!currentUserService.IsAuthenticated || currentUserService.UserId is null)
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                "Authentication is required to create a kost property.",
                ServiceErrorType.Unauthorized);
        }

        var currentUserId = currentUserService.UserId.Value;
        var isPrivileged = IsPrivilegedCaller();
        if (!isPrivileged && !currentUserService.IsInRole(nameof(UserRole.KostOwner)))
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                "You do not have permission to create a kost property.",
                ServiceErrorType.Forbidden);
        }

        var ownerResolution = await ResolveOwnerIdAsync(request.OwnerId, currentUserId, isPrivileged, cancellationToken);
        if (!ownerResolution.IsSuccess)
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                ownerResolution.Errors,
                ownerResolution.Message,
                ownerResolution.ErrorType);
        }

        var distinctFacilityIds = request.FacilityIds.Distinct().ToList();
        var facilityValidation = await LoadValidatedFacilitiesAsync(distinctFacilityIds, cancellationToken);
        if (!facilityValidation.IsSuccess)
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                facilityValidation.Errors,
                facilityValidation.Message,
                facilityValidation.ErrorType);
        }

        var activeOffices = await officeRepository.GetActiveAsync(cancellationToken);
        var now = DateTime.UtcNow;

        var kost = BuildKostEntity(
            request,
            ownerResolution.Data,
            currentUserId,
            now,
            distinctFacilityIds,
            activeOffices);

        await kostRepository.AddAsync(kost, cancellationToken);

        var response = BuildResponseDto(kost, facilityValidation.Data!, activeOffices);
        return ServiceResult<KostDetailResponseDto>.Success(
            response,
            "Kost property created successfully.");
    }

    public async Task<ServiceResult<KostDetailResponseDto>> UpdateAsync(
        Guid id,
        UpdateKostRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (id == Guid.Empty)
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                "Kost ID is required.",
                ServiceErrorType.Validation);
        }

        var validationResult = await updateValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct(),
                "Validation failed.",
                ServiceErrorType.Validation);
        }

        if (!currentUserService.IsAuthenticated || currentUserService.UserId is null)
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                "Authentication is required to update a kost property.",
                ServiceErrorType.Unauthorized);
        }

        var currentUserId = currentUserService.UserId.Value;
        var isPrivileged = IsPrivilegedCaller();
        if (!isPrivileged && !currentUserService.IsInRole(nameof(UserRole.KostOwner)))
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                "You do not have permission to update a kost property.",
                ServiceErrorType.Forbidden);
        }

        var existingKost = await kostRepository.GetByIdAsync(id, cancellationToken);
        if (existingKost is null)
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                $"Kost property '{id}' was not found.",
                ServiceErrorType.NotFound);
        }

        if (!isPrivileged)
        {
            if (existingKost.OwnerId != currentUserId)
            {
                return ServiceResult<KostDetailResponseDto>.Failure(
                    "You do not have permission to update this kost property.",
                    ServiceErrorType.Forbidden);
            }

            if (existingKost.Status == PublicationStatus.Archived)
            {
                return ServiceResult<KostDetailResponseDto>.Failure(
                    "Cannot update an archived kost property.",
                    ServiceErrorType.Validation);
            }
        }

        var ownerResolution = await ResolveOwnerIdAsync(request.OwnerId, currentUserId, isPrivileged, cancellationToken);
        if (!ownerResolution.IsSuccess)
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                ownerResolution.Errors,
                ownerResolution.Message,
                ownerResolution.ErrorType);
        }

        var distinctFacilityIds = request.FacilityIds.Distinct().ToList();
        var facilityValidation = await LoadValidatedFacilitiesAsync(distinctFacilityIds, cancellationToken);
        if (!facilityValidation.IsSuccess)
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                facilityValidation.Errors,
                facilityValidation.Message,
                facilityValidation.ErrorType);
        }

        var now = DateTime.UtcNow;
        var coordinatesChanged = existingKost.Latitude != request.Latitude
            || existingKost.Longitude != request.Longitude;

        IReadOnlyList<KostOfficeDistance>? recalculatedDistances = null;
        if (coordinatesChanged)
        {
            var activeOffices = await officeRepository.GetActiveAsync(cancellationToken);
            recalculatedDistances = BuildOfficeDistances(
                id,
                request.Latitude,
                request.Longitude,
                activeOffices,
                now);
        }

        var updatedKost = mapper.Map<KostProperty>(request);
        updatedKost.Id = id;
        updatedKost.OwnerId = ownerResolution.Data;
        updatedKost.UpdatedByUserId = currentUserId;
        updatedKost.UpdatedAt = now;
        PopulateImagesAndFacilities(updatedKost, request.Images, distinctFacilityIds);

        var updated = await kostRepository.UpdateAsync(updatedKost, recalculatedDistances, cancellationToken);
        if (!updated)
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                $"Kost property '{id}' was not found.",
                ServiceErrorType.NotFound);
        }

        var hydratedKost = await kostRepository.GetByIdWithDetailsAsync(id, cancellationToken);
        if (hydratedKost is null)
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                $"Kost property '{id}' was not found.",
                ServiceErrorType.NotFound);
        }

        var response = mapper.Map<KostDetailResponseDto>(hydratedKost);
        return ServiceResult<KostDetailResponseDto>.Success(
            response,
            "Kost property updated successfully.");
    }

    public async Task<ServiceResult<KostDetailResponseDto>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                "Kost ID is required.",
                ServiceErrorType.Validation);
        }

        var kost = await kostRepository.GetByIdWithDetailsAsync(id, cancellationToken);
        if (kost is null || !KostVisibilityHelper.CanView(kost, currentUserService))
        {
            return ServiceResult<KostDetailResponseDto>.Failure(
                $"Kost property '{id}' was not found.",
                ServiceErrorType.NotFound);
        }

        var response = mapper.Map<KostDetailResponseDto>(kost);
        return ServiceResult<KostDetailResponseDto>.Success(response);
    }

    public async Task<ServiceResult<PagedResult<KostSummaryDto>>> GetCatalogAsync(
        KostFilterQueryDto query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var validationResult = await filterValidator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
        {
            return ServiceResult<PagedResult<KostSummaryDto>>.Failure(
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct(),
                "Validation failed.",
                ServiceErrorType.Validation);
        }

        var normalizedQuery = new KostFilterQueryDto
        {
            SearchTerm = string.IsNullOrWhiteSpace(query.SearchTerm) ? null : query.SearchTerm.Trim(),
            Type = query.Type,
            MinPrice = query.MinPrice,
            MaxPrice = query.MaxPrice,
            MaxDistanceKm = query.MaxDistanceKm,
            OfficeId = query.OfficeId,
            FacilityIds = string.IsNullOrWhiteSpace(query.FacilityIds) ? null : query.FacilityIds.Trim(),
            AvailableOnly = query.AvailableOnly,
            SortBy = string.IsNullOrWhiteSpace(query.SortBy) ? "distance_asc" : query.SortBy.Trim().ToLowerInvariant(),
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };

        var result = await kostRepository.GetPagedAsync(normalizedQuery, cancellationToken);
        return ServiceResult<PagedResult<KostSummaryDto>>.Success(result);
    }

    private bool IsPrivilegedCaller() =>
        currentUserService.IsInRole(nameof(UserRole.Admin))
        || currentUserService.IsInRole(nameof(UserRole.HumanResources));

    private async Task<ServiceResult<Guid?>> ResolveOwnerIdAsync(
        Guid? requestedOwnerId,
        Guid currentUserId,
        bool isPrivileged,
        CancellationToken cancellationToken)
    {
        if (!isPrivileged)
        {
            if (requestedOwnerId.HasValue && requestedOwnerId.Value != currentUserId)
            {
                return ServiceResult<Guid?>.Failure(
                    "Kost owners cannot assign another owner to a kost property.",
                    ServiceErrorType.Forbidden);
            }

            return ServiceResult<Guid?>.Success(currentUserId);
        }

        if (!requestedOwnerId.HasValue)
        {
            return ServiceResult<Guid?>.Success(null);
        }

        var ownerExists = await userLookupRepository.ExistsAsync(requestedOwnerId.Value, cancellationToken);
        if (!ownerExists)
        {
            return ServiceResult<Guid?>.Failure(
                $"Owner user '{requestedOwnerId.Value}' was not found.",
                ServiceErrorType.NotFound);
        }

        return ServiceResult<Guid?>.Success(requestedOwnerId.Value);
    }

    private async Task<ServiceResult<IReadOnlyList<Facility>>> LoadValidatedFacilitiesAsync(
        IReadOnlyList<int> distinctFacilityIds,
        CancellationToken cancellationToken)
    {
        if (distinctFacilityIds.Count == 0)
        {
            return ServiceResult<IReadOnlyList<Facility>>.Success([]);
        }

        var facilities = await facilityRepository.GetByIdsAsync(distinctFacilityIds, cancellationToken);
        var foundIds = facilities.Select(f => f.Id).ToHashSet();
        var missingIds = distinctFacilityIds.Where(id => !foundIds.Contains(id)).ToList();

        if (missingIds.Count > 0)
        {
            return ServiceResult<IReadOnlyList<Facility>>.Failure(
                $"Facility ID(s) not found: {string.Join(", ", missingIds)}.",
                ServiceErrorType.Validation);
        }

        var invalidRoomFacilities = facilities
            .Where(f => f.Category == FacilityCategory.Room)
            .Select(f => $"{f.Id} ({f.Name})")
            .ToList();

        if (invalidRoomFacilities.Count > 0)
        {
            return ServiceResult<IReadOnlyList<Facility>>.Failure(
                $"Room-category facilities cannot be assigned at the kost level: {string.Join(", ", invalidRoomFacilities)}.",
                ServiceErrorType.Validation);
        }

        return ServiceResult<IReadOnlyList<Facility>>.Success(facilities);
    }

    private KostProperty BuildKostEntity(
        CreateKostRequestDto request,
        Guid? ownerId,
        Guid currentUserId,
        DateTime timestamp,
        IReadOnlyList<int> distinctFacilityIds,
        IReadOnlyList<Office> activeOffices)
    {
        var kost = mapper.Map<KostProperty>(request);
        kost.Id = Guid.NewGuid();
        kost.OwnerId = ownerId;
        kost.BasePriceMonthly = 0m;
        kost.Status = PublicationStatus.Draft;
        kost.CreatedByUserId = currentUserId;
        kost.CreatedAt = timestamp;
        kost.UpdatedAt = null;

        PopulateImagesAndFacilities(kost, request.Images, distinctFacilityIds);

        foreach (var distance in BuildOfficeDistances(kost.Id, kost.Latitude, kost.Longitude, activeOffices, timestamp))
        {
            kost.KostOfficeDistances.Add(distance);
        }

        return kost;
    }

    private void PopulateImagesAndFacilities(
        KostProperty kost,
        IReadOnlyList<CreateKostImageDto> images,
        IReadOnlyList<int> distinctFacilityIds)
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
            kost.KostFacilities.Add(new KostFacility
            {
                KostId = kost.Id,
                FacilityId = facilityId
            });
        }
    }

    private static IReadOnlyList<KostOfficeDistance> BuildOfficeDistances(
        Guid kostId,
        decimal latitude,
        decimal longitude,
        IReadOnlyList<Office> activeOffices,
        DateTime timestamp)
    {
        return activeOffices
            .Select(office => new KostOfficeDistance
            {
                KostId = kostId,
                OfficeId = office.Id,
                DistanceMeters = GeoDistanceCalculator.CalculateDistanceMeters(
                    latitude,
                    longitude,
                    office.Latitude,
                    office.Longitude),
                UpdatedAt = timestamp
            })
            .ToList();
    }

    private KostDetailResponseDto BuildResponseDto(
        KostProperty kost,
        IReadOnlyList<Facility> facilities,
        IReadOnlyList<Office> activeOffices)
    {
        var officeById = activeOffices.ToDictionary(o => o.Id);
        var mappedFacilities = mapper.Map<IReadOnlyList<KostFacilityItemDto>>(facilities);
        var mappedDistances = kost.KostOfficeDistances
            .OrderBy(d => d.DistanceMeters)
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

        return mapper.Map<KostDetailResponseDto>(kost) with
        {
            Facilities = mappedFacilities,
            OfficeDistances = mappedDistances
        };
    }
}
