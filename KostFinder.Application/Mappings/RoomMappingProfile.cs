using AutoMapper;
using KostFinder.Application.DTOs.Rooms;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Mappings;

public class RoomMappingProfile : Profile
{
    public RoomMappingProfile()
    {
        CreateMap<CreateRoomImageDto, RoomImage>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.RoomId, opt => opt.Ignore())
            .ForMember(dest => dest.Room, opt => opt.Ignore())
            .ForMember(dest => dest.ImagePath, opt => opt.MapFrom(src => src.ImagePath.Trim()))
            .ForMember(dest => dest.ThumbnailPath, opt => opt.MapFrom(src => src.ThumbnailPath.Trim()))
            .ForMember(dest => dest.Caption, opt => opt.MapFrom(src => (src.Caption ?? string.Empty).Trim()));

        CreateMap<RoomUpsertRequestDto, Room>()
            .Include<CreateRoomRequestDto, Room>()
            .Include<UpdateRoomRequestDto, Room>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.KostId, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Kost, opt => opt.Ignore())
            .ForMember(dest => dest.Images, opt => opt.Ignore())
            .ForMember(dest => dest.RoomFacilities, opt => opt.Ignore())
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Trim()))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => (src.Description ?? string.Empty).Trim()));

        CreateMap<CreateRoomRequestDto, Room>();
        CreateMap<UpdateRoomRequestDto, Room>();

        CreateMap<RoomImage, RoomImageDto>();
        CreateMap<Facility, RoomFacilityItemDto>();

        CreateMap<RoomFacility, RoomFacilityItemDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.FacilityId))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Facility != null ? src.Facility.Name : string.Empty))
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Facility != null ? src.Facility.Category : default))
            .ForMember(dest => dest.IconName, opt => opt.MapFrom(src => src.Facility != null ? src.Facility.IconName : string.Empty));

        CreateMap<Room, RoomDetailResponseDto>()
            .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images.OrderBy(i => i.DisplayOrder).ToList()))
            .ForMember(dest => dest.Facilities, opt => opt.MapFrom(src =>
                src.RoomFacilities
                    .OrderBy(rf => rf.Facility != null ? rf.Facility.Category : default)
                    .ThenBy(rf => rf.Facility != null ? rf.Facility.Name : string.Empty)
                    .ToList()));
    }
}
