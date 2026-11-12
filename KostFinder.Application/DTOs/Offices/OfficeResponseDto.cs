namespace KostFinder.Application.DTOs.Offices;

public record OfficeResponseDto(
    Guid Id = default,
    string Name = "",
    string Address = "",
    string City = "",
    decimal Latitude = 0m,
    decimal Longitude = 0m,
    bool IsActive = true,
    DateTime CreatedAt = default,
    DateTime? UpdatedAt = null
);
