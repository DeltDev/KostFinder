using AutoMapper;
using KostFinder.Application.DTOs.Offices;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Mappings;

public class OfficeMappingProfile : Profile
{
    public OfficeMappingProfile()
    {
        CreateMap<Office, OfficeResponseDto>();
    }
}
