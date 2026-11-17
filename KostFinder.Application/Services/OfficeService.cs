using AutoMapper;
using FluentValidation;
using KostFinder.Application.Common.Helpers;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Offices;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Services;

public class OfficeService(
    IOfficeRepository officeRepository,
    IKostRepository kostRepository,
    IValidator<CreateOfficeRequestDto> createValidator,
    IValidator<UpdateOfficeRequestDto> updateValidator,
    IMapper mapper
) : IOfficeService
{
    public async Task<ServiceResult<IReadOnlyList<OfficeResponseDto>>> GetActiveOfficesAsync(
        CancellationToken cancellationToken = default
    )
    {
        var offices = await officeRepository.GetActiveAsync(cancellationToken);
        var mappedOffices = mapper.Map<IReadOnlyList<OfficeResponseDto>>(offices);

        return ServiceResult<IReadOnlyList<OfficeResponseDto>>.Success(
            mappedOffices,
            "Active offices retrieved successfully."
        );
    }

    public async Task<ServiceResult<IReadOnlyList<OfficeResponseDto>>> GetAllOfficesAsync(
        OfficeFilterQueryDto? query = null,
        CancellationToken cancellationToken = default
    )
    {
        var offices = await officeRepository.GetAllAsync(query, cancellationToken);
        var mappedOffices = mapper.Map<IReadOnlyList<OfficeResponseDto>>(offices);

        return ServiceResult<IReadOnlyList<OfficeResponseDto>>.Success(
            mappedOffices,
            "Offices retrieved successfully."
        );
    }

    public async Task<ServiceResult<OfficeSummaryDto>> GetOfficeSummaryAsync(
        CancellationToken cancellationToken = default
    )
    {
        var summary = await officeRepository.GetSummaryAsync(cancellationToken);

        return ServiceResult<OfficeSummaryDto>.Success(
            summary,
            "Office summary retrieved successfully."
        );
    }

    public async Task<ServiceResult<OfficeResponseDto>> CreateOfficeAsync(
        CreateOfficeRequestDto request,
        CancellationToken cancellationToken = default
    )
    {
        var validationResult = await createValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            return ServiceResult<OfficeResponseDto>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct()
            );

        var trimmedName = request.Name.Trim();
        var exists = await officeRepository.ExistsByNameAsync(trimmedName, cancellationToken);
        if (exists)
            return ServiceResult<OfficeResponseDto>.Failure(
                $"An office named '{trimmedName}' already exists.",
                ServiceErrorType.Conflict
            );

        var now = DateTime.UtcNow;

        var office = mapper.Map<Office>(request);
        office.Id = Guid.NewGuid();
        office.Name = trimmedName;
        office.Address = request.Address.Trim();
        office.City = request.City.Trim();
        office.IsActive = true;
        office.CreatedAt = now;
        office.UpdatedAt = null;

        var distances = await BuildDistancesForOfficeAsync(
            office.Id,
            office.Latitude,
            office.Longitude,
            now,
            cancellationToken
        );

        foreach (var distance in distances)
            office.KostOfficeDistances.Add(distance);

        await officeRepository.AddAsync(office, cancellationToken);

        var response = mapper.Map<OfficeResponseDto>(office);
        return ServiceResult<OfficeResponseDto>.Success(response, "Office created successfully.");
    }

    public async Task<ServiceResult<OfficeResponseDto>> UpdateOfficeAsync(
        Guid id,
        UpdateOfficeRequestDto request,
        CancellationToken cancellationToken = default
    )
    {
        if (id == Guid.Empty)
            return ServiceResult<OfficeResponseDto>.Failure(
                "Office ID is required.",
                ServiceErrorType.Validation
            );

        var validationResult = await updateValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            return ServiceResult<OfficeResponseDto>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct()
            );

        var existingOffice = await officeRepository.GetByIdAsync(id, cancellationToken);
        if (existingOffice is null)
            return ServiceResult<OfficeResponseDto>.Failure(
                $"Office '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        var trimmedName = request.Name.Trim();
        var nameChanged = !string.Equals(
            existingOffice.Name.Trim(),
            trimmedName,
            StringComparison.OrdinalIgnoreCase
        );

        if (nameChanged && await officeRepository.ExistsByNameAsync(trimmedName, cancellationToken))
            return ServiceResult<OfficeResponseDto>.Failure(
                $"An office named '{trimmedName}' already exists.",
                ServiceErrorType.Conflict
            );

        var now = DateTime.UtcNow;
        var targetIsActive = request.IsActive!.Value;
        var coordinatesChanged =
            existingOffice.Latitude != request.Latitude
            || existingOffice.Longitude != request.Longitude;
        var activatedToTrue = !existingOffice.IsActive && targetIsActive;

        IReadOnlyList<KostOfficeDistance>? recalculatedDistances = null;
        if (coordinatesChanged || activatedToTrue)
            recalculatedDistances = await BuildDistancesForOfficeAsync(
                id,
                request.Latitude,
                request.Longitude,
                now,
                cancellationToken
            );

        var updatedOffice = mapper.Map<Office>(request);
        updatedOffice.Id = id;
        updatedOffice.Name = trimmedName;
        updatedOffice.Address = request.Address.Trim();
        updatedOffice.City = request.City.Trim();
        updatedOffice.IsActive = targetIsActive;
        updatedOffice.CreatedAt = existingOffice.CreatedAt;
        updatedOffice.UpdatedAt = now;

        var updated = await officeRepository.UpdateAsync(
            updatedOffice,
            recalculatedDistances,
            cancellationToken
        );
        if (!updated)
            return ServiceResult<OfficeResponseDto>.Failure(
                $"Office '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        var response = mapper.Map<OfficeResponseDto>(updatedOffice);

        return ServiceResult<OfficeResponseDto>.Success(response, "Office updated successfully.");
    }

    public async Task<ServiceResult<bool>> DeleteOfficeAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        if (id == Guid.Empty)
            return ServiceResult<bool>.Failure(
                "Office ID is required.",
                ServiceErrorType.Validation
            );

        var deletedAt = DateTime.UtcNow;
        var deleted = await officeRepository.SoftDeleteAsync(id, deletedAt, cancellationToken);
        if (!deleted)
            return ServiceResult<bool>.Failure(
                $"Office '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        return ServiceResult<bool>.Success(true, "Office deleted successfully.");
    }

    public async Task<ServiceResult<OfficeResponseDto>> RestoreOfficeAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        if (id == Guid.Empty)
            return ServiceResult<OfficeResponseDto>.Failure(
                "Office ID is required.",
                ServiceErrorType.Validation
            );

        var existingOffice = await officeRepository.GetByIdIncludingDeletedAsync(
            id,
            cancellationToken
        );
        if (existingOffice is null)
            return ServiceResult<OfficeResponseDto>.Failure(
                $"Office '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        if (existingOffice.DeletedAt is null)
            return ServiceResult<OfficeResponseDto>.Failure(
                $"Office '{id}' is not deleted.",
                ServiceErrorType.Conflict
            );

        var trimmedName = existingOffice.Name.Trim();
        if (await officeRepository.ExistsByNameAsync(trimmedName, cancellationToken))
            return ServiceResult<OfficeResponseDto>.Failure(
                $"An office named '{trimmedName}' already exists.",
                ServiceErrorType.Conflict
            );

        var now = DateTime.UtcNow;
        var recalculatedDistances = await BuildDistancesForOfficeAsync(
            id,
            existingOffice.Latitude,
            existingOffice.Longitude,
            now,
            cancellationToken
        );

        var restored = await officeRepository.RestoreAsync(
            id,
            now,
            recalculatedDistances,
            cancellationToken
        );

        if (!restored)
            return ServiceResult<OfficeResponseDto>.Failure(
                $"Office '{id}' was not found.",
                ServiceErrorType.NotFound
            );

        existingOffice.DeletedAt = null;
        existingOffice.UpdatedAt = now;

        var response = mapper.Map<OfficeResponseDto>(existingOffice);

        return ServiceResult<OfficeResponseDto>.Success(response, "Office restored successfully.");
    }

    private async Task<IReadOnlyList<KostOfficeDistance>> BuildDistancesForOfficeAsync(
        Guid officeId,
        decimal latitude,
        decimal longitude,
        DateTime timestamp,
        CancellationToken cancellationToken
    )
    {
        var kostCoordinates = await kostRepository.GetAllCoordinatesAsync(cancellationToken);

        return KostOfficeDistanceHelper.BuildForOffice(
            officeId,
            latitude,
            longitude,
            kostCoordinates,
            timestamp
        );
    }
}
