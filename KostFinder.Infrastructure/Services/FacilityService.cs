using AutoMapper;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Facilities;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Models;

namespace KostFinder.Infrastructure.Services;

public class FacilityService (
    IFacilityRepository facilityRepository,
    IMapper mapper
    ): IFacilityService
{
    public async Task<ServiceResult<IReadOnlyList<FacilityCategoryGroupDto>>> GetFacilitiesAsync(
        CancellationToken cancellationToken = default)
    {
        var facilities = await facilityRepository.GetAllAsync(cancellationToken);

        var groups = facilities
            .GroupBy(f => f.Category)
            .OrderBy(g => g.Key)
            .Select(g => new FacilityCategoryGroupDto
            {
                Category = g.Key.ToString(),
                Facilities = mapper.Map<IReadOnlyList<FacilityDto>>(g.ToList())
            })
            .ToList();

        return ServiceResult<IReadOnlyList<FacilityCategoryGroupDto>>.Success(groups);
    }

    public async Task<ServiceResult<CreateFacilityDtoResponse>> CreateFacilityAsync(
        CreateFacilityDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var facilityName = dto.Name.Trim();
        var iconName = dto.IconName.Trim();

        if (await facilityRepository.FacilityNameExistsAsync(facilityName, cancellationToken))
        {
            return ServiceResult<CreateFacilityDtoResponse>.Failure(
                $"A facility named '{facilityName}' already exists.",
                ServiceErrorType.Conflict);
        }

        var facility = mapper.Map<Facility>(dto);
        facility.Name = facilityName;
        facility.IconName = iconName;

        await facilityRepository.AddAsync(facility, cancellationToken);

        return ServiceResult<CreateFacilityDtoResponse>.Success(mapper.Map<CreateFacilityDtoResponse>(facility));
    }

    public async Task<ServiceResult<UpdateFacilityDtoResponse>> UpdateFacilityAsync(
        int id,
        UpdateFacilityDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var facility = await facilityRepository.GetByIdAsync(id, cancellationToken);
        if (facility is null)
        {
            return ServiceResult<UpdateFacilityDtoResponse>.Failure(
                $"Facility with id '{id}' was not found.",
                ServiceErrorType.NotFound);
        }

        var facilityName = dto.Name.Trim();
        var iconName = dto.IconName.Trim();

        mapper.Map(dto, facility);
        facility.Name = facilityName;
        facility.IconName = iconName;

        await facilityRepository.UpdateAsync(facility, cancellationToken);

        return ServiceResult<UpdateFacilityDtoResponse>.Success(mapper.Map<UpdateFacilityDtoResponse>(facility));
    }

    public async Task<ServiceResult<bool>> DeleteFacilityAsync(int id, CancellationToken cancellationToken = default)
    {
        var facility = await facilityRepository.GetByIdAsync(id, cancellationToken);

        if (facility is null)
        {
            return ServiceResult<bool>.Failure(
                $"Facility with id '{id}' was not found.",
                ServiceErrorType.NotFound);
        }
        await facilityRepository.DeleteAsync(facility, cancellationToken);

        return ServiceResult<bool>.Success(true);
    }
}
