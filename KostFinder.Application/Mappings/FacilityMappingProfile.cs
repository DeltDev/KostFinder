using AutoMapper;
using KostFinder.Application.DTOs.Facilities;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Mappings;

public class FacilityMappingProfile : Profile
{
    public FacilityMappingProfile()
    {
        CreateMap<Facility, FacilityDto>();
    }    
}