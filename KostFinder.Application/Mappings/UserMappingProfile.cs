using AutoMapper;
using KostFinder.Application.DTOs.Users;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Mappings;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<User, UserResponseDto>();
    }
}