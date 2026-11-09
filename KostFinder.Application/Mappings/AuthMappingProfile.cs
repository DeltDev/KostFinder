using AutoMapper;
using KostFinder.Application.DTOs.Auth;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Mappings;

public class AuthMappingProfile : Profile
{
    public AuthMappingProfile()
    {
        CreateMap<User, AuthUserDto>()
            .ForMember(dest => dest.Roles, opt => opt.MapFrom(src => new List<string> { src.Role.ToString() }));
    }
}

