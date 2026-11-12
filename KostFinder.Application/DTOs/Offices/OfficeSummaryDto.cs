namespace KostFinder.Application.DTOs.Offices;

public record OfficeSummaryDto(
    int TotalOffices = 0,
    int ActiveOffices = 0,
    int TotalCities = 0
);
