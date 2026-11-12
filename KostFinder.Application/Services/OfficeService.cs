using AutoMapper;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Offices;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;

namespace KostFinder.Application.Services;

public class OfficeService(
    IOfficeRepository officeRepository,
    IMapper mapper
) : IOfficeService
{
    public async Task<ServiceResult<IReadOnlyList<OfficeResponseDto>>> GetAllOfficesAsync(
        OfficeFilterQueryDto? query = null,
        CancellationToken cancellationToken = default)
    {
        var offices = await officeRepository.GetAllAsync(query, cancellationToken);
        var mappedOffices = mapper.Map<IReadOnlyList<OfficeResponseDto>>(offices);

        return ServiceResult<IReadOnlyList<OfficeResponseDto>>.Success(
            mappedOffices,
            "Offices retrieved successfully."
        );
    }

    public async Task<ServiceResult<OfficeSummaryDto>> GetOfficeSummaryAsync(
        CancellationToken cancellationToken = default)
    {
        var summary = await officeRepository.GetSummaryAsync(cancellationToken);

        return ServiceResult<OfficeSummaryDto>.Success(
            summary,
            "Office summary retrieved successfully."
        );
    }
}