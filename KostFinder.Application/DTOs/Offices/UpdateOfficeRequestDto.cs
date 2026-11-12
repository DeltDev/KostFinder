namespace KostFinder.Application.DTOs.Offices;

public record UpdateOfficeRequestDto(
    string Name = "",
    string Address = "",
    string City = "",
    decimal Latitude = 0m,
    decimal Longitude = 0m,
    bool? IsActive = null
);
