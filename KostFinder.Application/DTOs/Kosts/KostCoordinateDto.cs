namespace KostFinder.Application.DTOs.Kosts;

public record KostCoordinateDto(
    Guid Id,
    decimal Latitude,
    decimal Longitude
);
