using AutoMapper;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Facilities;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;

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
}