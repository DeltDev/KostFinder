using AutoMapper;
using FluentValidation;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Facilities;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Application.Validators.Facilities;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Services;

public class FacilityService(
    IFacilityRepository facilityRepository,
    IMapper mapper,
    IValidator<FacilityQueryDto> queryValidator,
    IValidator<CreateFacilityDto> createValidator,
    IValidator<UpdateFacilityDto> updateValidator)
    : IFacilityService
{
    public async Task<ServiceResult<PagedResult<FacilityDto>>> GetFacilitiesAsync(
        FacilityQueryDto query,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(query);

        var validationResult = await queryValidator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
            return ServiceResult<PagedResult<FacilityDto>>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct()
            );

        var page = await facilityRepository.GetPagedAsync(query, cancellationToken);

        return ServiceResult<PagedResult<FacilityDto>>.Success(
            new PagedResult<FacilityDto>
            {
                Items = mapper.Map<IReadOnlyList<FacilityDto>>(page.Items),
                PageNumber = page.PageNumber,
                PageSize = page.PageSize,
                TotalCount = page.TotalCount,
            }
        );
    }

    public async Task<ServiceResult<IReadOnlyList<FacilityDto>>> GetAllFacilitiesAsync(
        IReadOnlyList<FacilityCategory>? categories = null,
        CancellationToken cancellationToken = default
    )
    {
        var facilities = await facilityRepository.GetAllAsync(categories, cancellationToken);
        var dtos = mapper.Map<IReadOnlyList<FacilityDto>>(facilities);

        return ServiceResult<IReadOnlyList<FacilityDto>>.Success(dtos);
    }

    public async Task<ServiceResult<CreateFacilityDtoResponse>> CreateFacilityAsync(
        CreateFacilityDto dto,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(dto);

        var validationResult = await createValidator.ValidateAsync(dto, cancellationToken);
        if (!validationResult.IsValid)
            return ServiceResult<CreateFacilityDtoResponse>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct()
            );

        var facilityName = dto.Name.Trim();
        var iconName = dto.IconName.Trim();

        if (await facilityRepository.FacilityNameExistsAsync(facilityName, cancellationToken))
        {
            return ServiceResult<CreateFacilityDtoResponse>.Failure(
                $"A facility named '{facilityName}' already exists.",
                ServiceErrorType.Conflict
            );
        }

        var facility = mapper.Map<Facility>(dto);
        facility.Name = facilityName;
        facility.IconName = iconName;

        await facilityRepository.AddAsync(facility, cancellationToken);

        return ServiceResult<CreateFacilityDtoResponse>.Success(
            mapper.Map<CreateFacilityDtoResponse>(facility)
        );
    }

    public async Task<ServiceResult<UpdateFacilityDtoResponse>> UpdateFacilityAsync(
        int id,
        UpdateFacilityDto dto,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(dto);

        var validationResult = await updateValidator.ValidateAsync(dto, cancellationToken);
        if (!validationResult.IsValid)
            return ServiceResult<UpdateFacilityDtoResponse>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct()
            );

        var facility = await facilityRepository.GetByIdAsync(id, cancellationToken);
        if (facility is null)
        {
            return ServiceResult<UpdateFacilityDtoResponse>.Failure(
                $"Facility with id '{id}' was not found.",
                ServiceErrorType.NotFound
            );
        }

        var facilityName = dto.Name.Trim();
        var iconName = dto.IconName.Trim();

        mapper.Map(dto, facility);
        facility.Name = facilityName;
        facility.IconName = iconName;

        await facilityRepository.UpdateAsync(facility, cancellationToken);

        return ServiceResult<UpdateFacilityDtoResponse>.Success(
            mapper.Map<UpdateFacilityDtoResponse>(facility)
        );
    }

    public async Task<ServiceResult<bool>> DeleteFacilityAsync(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        var facility = await facilityRepository.GetByIdAsync(id, cancellationToken);

        if (facility is null)
        {
            return ServiceResult<bool>.Failure(
                $"Facility with id '{id}' was not found.",
                ServiceErrorType.NotFound
            );
        }
        await facilityRepository.DeleteAsync(facility, cancellationToken);

        return ServiceResult<bool>.Success(true);
    }
}
