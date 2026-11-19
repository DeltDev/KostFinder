using AutoMapper;
using KostFinder.Application.Common.Helpers;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Mappings;

public class KostMappingProfile : Profile
{
    public KostMappingProfile()
    {
        CreateMap<CreateKostImageDto, KostImage>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.KostId, opt => opt.Ignore())
            .ForMember(dest => dest.Kost, opt => opt.Ignore())
            .ForMember(dest => dest.ImagePath, opt => opt.MapFrom(src => src.ImagePath.Trim()))
            .ForMember(
                dest => dest.ThumbnailPath,
                opt => opt.MapFrom(src => src.ThumbnailPath.Trim())
            )
            .ForMember(dest => dest.Caption, opt => opt.MapFrom(src => src.Caption.Trim()));

        CreateMap<CreateKostRequestDto, KostProperty>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.OwnerId, opt => opt.Ignore())
            .ForMember(dest => dest.BasePriceMonthly, opt => opt.Ignore())
            .ForMember(dest => dest.Status, opt => opt.Ignore())
            .ForMember(dest => dest.IsRecommended, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedByUserId, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedByUserId, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedAt, opt => opt.Ignore())
            .ForMember(dest => dest.ConcurrencyStamp, opt => opt.Ignore())
            .ForMember(dest => dest.Rooms, opt => opt.Ignore())
            .ForMember(dest => dest.Images, opt => opt.Ignore())
            .ForMember(dest => dest.KostFacilities, opt => opt.Ignore())
            .ForMember(dest => dest.KostOfficeDistances, opt => opt.Ignore())
            .ForMember(dest => dest.Reviews, opt => opt.Ignore())
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Trim()))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description.Trim()))
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address.Trim()))
            .ForMember(dest => dest.GmapsUrl, opt => opt.MapFrom(src => src.GmapsUrl.Trim()))
            .ForMember(dest => dest.ContactName, opt => opt.MapFrom(src => src.ContactName.Trim()))
            .ForMember(
                dest => dest.ContactNumber,
                opt =>
                    opt.MapFrom(src =>
                        PhoneNumberNormalizer.NormalizeToIndonesianWhatsApp(src.ContactNumber)
                    )
            );

        CreateMap<UpdateKostRequestDto, KostProperty>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.OwnerId, opt => opt.Ignore())
            .ForMember(dest => dest.BasePriceMonthly, opt => opt.Ignore())
            .ForMember(dest => dest.Status, opt => opt.Ignore())
            .ForMember(dest => dest.IsRecommended, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedByUserId, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedByUserId, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedAt, opt => opt.Ignore())
            .ForMember(dest => dest.ConcurrencyStamp, opt => opt.Ignore())
            .ForMember(dest => dest.Rooms, opt => opt.Ignore())
            .ForMember(dest => dest.Images, opt => opt.Ignore())
            .ForMember(dest => dest.KostFacilities, opt => opt.Ignore())
            .ForMember(dest => dest.KostOfficeDistances, opt => opt.Ignore())
            .ForMember(dest => dest.Reviews, opt => opt.Ignore())
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Trim()))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description.Trim()))
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address.Trim()))
            .ForMember(dest => dest.GmapsUrl, opt => opt.MapFrom(src => src.GmapsUrl.Trim()))
            .ForMember(dest => dest.ContactName, opt => opt.MapFrom(src => src.ContactName.Trim()))
            .ForMember(
                dest => dest.ContactNumber,
                opt =>
                    opt.MapFrom(src =>
                        PhoneNumberNormalizer.NormalizeToIndonesianWhatsApp(src.ContactNumber)
                    )
            );

        CreateMap<KostImage, KostImageDto>();
        CreateMap<Facility, KostFacilityItemDto>();

        CreateMap<KostFacility, KostFacilityItemDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.FacilityId))
            .ForMember(
                dest => dest.Name,
                opt => opt.MapFrom(src => src.Facility != null ? src.Facility.Name : string.Empty)
            )
            .ForMember(
                dest => dest.Category,
                opt => opt.MapFrom(src => src.Facility != null ? src.Facility.Category : default)
            )
            .ForMember(
                dest => dest.IconName,
                opt =>
                    opt.MapFrom(src => src.Facility != null ? src.Facility.IconName : string.Empty)
            );

        CreateMap<KostOfficeDistance, KostOfficeDistanceDto>()
            .ForMember(
                dest => dest.OfficeName,
                opt => opt.MapFrom(src => src.Office != null ? src.Office.Name : string.Empty)
            )
            .ForMember(
                dest => dest.City,
                opt => opt.MapFrom(src => src.Office != null ? src.Office.City : string.Empty)
            );

        CreateMap<KostProperty, KostDetailResponseDto>()
            .ForMember(
                dest => dest.Images,
                opt => opt.MapFrom(src => src.Images.OrderBy(i => i.DisplayOrder).ToList())
            )
            .ForMember(
                dest => dest.Facilities,
                opt =>
                    opt.MapFrom(src =>
                        src.KostFacilities.OrderBy(kf =>
                                kf.Facility != null ? kf.Facility.Category : default
                            )
                            .ThenBy(kf => kf.Facility != null ? kf.Facility.Name : string.Empty)
                            .ToList()
                    )
            )
            .ForMember(
                dest => dest.OfficeDistances,
                opt =>
                    opt.MapFrom(src =>
                        src.KostOfficeDistances.Where(d => d.Office == null || d.Office.IsActive)
                            .OrderBy(d => d.DistanceMeters)
                            .ToList()
                    )
            )
            .ForMember(
                dest => dest.Rooms,
                opt =>
                    opt.MapFrom(src =>
                        src.Rooms.OrderBy(r => r.PriceMonthly).ThenBy(r => r.Name).ToList()
                    )
            );
    }
}
