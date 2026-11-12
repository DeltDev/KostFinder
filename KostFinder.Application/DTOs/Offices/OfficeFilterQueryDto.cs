namespace KostFinder.Application.DTOs.Offices;

public record OfficeFilterQueryDto(
    string? Search = null,
    bool? IsActive = null
);
