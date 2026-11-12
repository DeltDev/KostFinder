using AutoMapper;
using FluentValidation;
using KostFinder.Application.Common.Helpers;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Offices;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Services;

public class OfficeService(
    IOfficeRepository officeRepository,
    IKostRepository kostRepository,
    IValidator<CreateOfficeRequestDto> createValidator,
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

    public async Task<ServiceResult<OfficeResponseDto>> CreateOfficeAsync(
        CreateOfficeRequestDto request,
        CancellationToken cancellationToken = default
    )
    {
        var validationResult = await createValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            return ServiceResult<OfficeResponseDto>.Failure(
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct(),
                "Validation failed.",
                ServiceErrorType.Validation
            );

        var trimmedName = request.Name.Trim();
        var exists = await officeRepository.ExistsByNameAsync(trimmedName, cancellationToken);
        if (exists)
            return ServiceResult<OfficeResponseDto>.Failure(
                $"An office named '{trimmedName}' already exists.",
                ServiceErrorType.Conflict
            );

        var now = DateTime.UtcNow;

        var office = mapper.Map<Office>(request);
        office.Id = Guid.NewGuid();
        office.Name = trimmedName;
        office.Address = request.Address.Trim();
        office.City = request.City.Trim();
        office.IsActive = true;
        office.CreatedAt = now;
        office.UpdatedAt = null;

        var kostCoordinates = await kostRepository.GetAllCoordinatesAsync(cancellationToken);
        var distances = KostOfficeDistanceHelper.BuildForOffice(
            office.Id, office.Latitude, office.Longitude, kostCoordinates, now
        );

        foreach (var distance in distances)
            office.KostOfficeDistances.Add(distance);

        await officeRepository.AddAsync(office, cancellationToken);

        var response = mapper.Map<OfficeResponseDto>(office);
        return ServiceResult<OfficeResponseDto>.Success(
            response,
            "Office created successfully."
        );
    }
}