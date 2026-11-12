namespace KostFinder.Application.DTOs.Offices;

public record CreateOfficeRequestDto(
    string Name = "",
    string Address = "",
    string City = "",
    decimal Latitude = 0m,
    decimal Longitude = 0m
);
