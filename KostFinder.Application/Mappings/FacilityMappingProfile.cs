using AutoMapper;
using KostFinder.Application.DTOs.Facilities;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Mappings;

public class FacilityMappingProfile : Profile
{
    public FacilityMappingProfile()
    {
        CreateMap<Facility, FacilityDto>()
            .ForMember(dest => dest.FacilityCategory, opt => opt.MapFrom(src => src.Category));

        CreateMap<CreateFacilityDto, Facility>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.FacilityCategory))
            .ForMember(dest => dest.KostFacilities, opt => opt.Ignore())
            .ForMember(dest => dest.RoomFacilities, opt => opt.Ignore());

        CreateMap<Facility, CreateFacilityDtoResponse>()
            .ForMember(dest => dest.FacilityCategory, opt => opt.MapFrom(src => src.Category));
        
        CreateMap<UpdateFacilityDto, Facility>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.FacilityCategory))
            .ForMember(dest => dest.KostFacilities, opt => opt.Ignore())
            .ForMember(dest => dest.RoomFacilities, opt => opt.Ignore());

        CreateMap<Facility, UpdateFacilityDtoResponse>()
            .ForMember(dest => dest.FacilityCategory, opt => opt.MapFrom(src => src.Category));
    }    
}