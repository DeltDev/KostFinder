using AutoMapper;
using FluentValidation;
using KostFinder.Application.Common.Helpers;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Rooms;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Services;

public class RoomService(
    IValidator<CreateRoomRequestDto> createValidator,
    IKostRepository kostRepository,
    IRoomRepository roomRepository,
    IFacilityRepository facilityRepository,
    ICurrentUserService currentUserService,
    IMapper mapper
) : IRoomService
{
    public async Task<ServiceResult<RoomDetailResponseDto>> CreateAsync(
        Guid kostId,
        CreateRoomRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (kostId == Guid.Empty)
        {
            return ServiceResult<RoomDetailResponseDto>.Failure(
                "Kost ID is required.",
                ServiceErrorType.Validation);
        }

        var validationResult = await createValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return ServiceResult<RoomDetailResponseDto>.Failure(
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct(),
                "Validation failed.",
                ServiceErrorType.Validation);
        }

        if (!currentUserService.IsAuthenticated || currentUserService.UserId is null)
        {
            return ServiceResult<RoomDetailResponseDto>.Failure(
                "Authentication is required to create a room.",
                ServiceErrorType.Unauthorized);
        }

        var currentUserId = currentUserService.UserId.Value;

        var accessValidation = await ValidateParentKostAccessAsync(kostId, currentUserId, cancellationToken);
        if (!accessValidation.IsSuccess)
        {
            return ServiceResult<RoomDetailResponseDto>.Failure(
                accessValidation.Errors,
                accessValidation.Message,
                accessValidation.ErrorType);
        }

        var normalizedName = request.Name.Trim();
        var duplicateNameExists = await roomRepository.ExistsByNameAsync(kostId, normalizedName, cancellationToken);
        if (duplicateNameExists)
        {
            return ServiceResult<RoomDetailResponseDto>.Failure(
                $"A room with the name '{normalizedName}' already exists for this kost property.",
                ServiceErrorType.Conflict);
        }

        var distinctFacilityIds = request.FacilityIds.Distinct().ToList();
        var facilityValidation = await LoadValidatedRoomFacilitiesAsync(distinctFacilityIds, cancellationToken);
        if (!facilityValidation.IsSuccess)
        {
            return ServiceResult<RoomDetailResponseDto>.Failure(
                facilityValidation.Errors,
                facilityValidation.Message,
                facilityValidation.ErrorType);
        }

        var now = DateTime.UtcNow;
        var room = BuildRoomEntity(kostId, request, now, distinctFacilityIds);

        await roomRepository.AddAsync(room, currentUserId, cancellationToken);

        var response = BuildResponseDto(room, facilityValidation.Data!);
        return ServiceResult<RoomDetailResponseDto>.Success(
            response,
            "Room created successfully.");
    }

    public async Task<ServiceResult<RoomDetailResponseDto>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
        {
            return ServiceResult<RoomDetailResponseDto>.Failure(
                "Room ID is required.",
                ServiceErrorType.Validation);
        }

        var room = await roomRepository.GetByIdWithDetailsAsync(id, cancellationToken);
        if (room is null || room.Kost is null || !KostVisibilityHelper.CanView(room.Kost, currentUserService))
        {
            return ServiceResult<RoomDetailResponseDto>.Failure(
                $"Room '{id}' was not found.",
                ServiceErrorType.NotFound);
        }

        var response = mapper.Map<RoomDetailResponseDto>(room);
        return ServiceResult<RoomDetailResponseDto>.Success(response);
    }

    private async Task<ServiceResult<KostProperty>> ValidateParentKostAccessAsync(
        Guid kostId,
        Guid currentUserId,
        CancellationToken cancellationToken)
    {
        var isPrivileged = currentUserService.IsInRole(nameof(UserRole.Admin))
            || currentUserService.IsInRole(nameof(UserRole.HumanResources));

        if (!isPrivileged && !currentUserService.IsInRole(nameof(UserRole.KostOwner)))
        {
            return ServiceResult<KostProperty>.Failure(
                "You do not have permission to create a room.",
                ServiceErrorType.Forbidden);
        }

        var kost = await kostRepository.GetByIdAsync(kostId, cancellationToken);
        if (kost is null)
        {
            return ServiceResult<KostProperty>.Failure(
                $"Kost property '{kostId}' was not found.",
                ServiceErrorType.NotFound);
        }

        if (!isPrivileged)
        {
            if (kost.OwnerId != currentUserId)
            {
                return ServiceResult<KostProperty>.Failure(
                    "You do not have permission to add rooms to this kost property.",
                    ServiceErrorType.Forbidden);
            }

            if (kost.Status == PublicationStatus.Archived)
            {
                return ServiceResult<KostProperty>.Failure(
                    "Cannot add a room to an archived kost property.",
                    ServiceErrorType.Validation);
            }
        }

        return ServiceResult<KostProperty>.Success(kost);
    }

    private async Task<ServiceResult<IReadOnlyList<Facility>>> LoadValidatedRoomFacilitiesAsync(
        IReadOnlyList<int> distinctFacilityIds,
        CancellationToken cancellationToken)
    {
        if (distinctFacilityIds.Count == 0)
        {
            return ServiceResult<IReadOnlyList<Facility>>.Success([]);
        }

        var facilities = await facilityRepository.GetByIdsAsync(distinctFacilityIds, cancellationToken);
        var foundIds = facilities.Select(f => f.Id).ToHashSet();
        var missingIds = distinctFacilityIds.Where(id => !foundIds.Contains(id)).ToList();

        if (missingIds.Count > 0)
        {
            return ServiceResult<IReadOnlyList<Facility>>.Failure(
                $"Facility ID(s) not found: {string.Join(", ", missingIds)}.",
                ServiceErrorType.Validation);
        }

        var invalidFacilities = facilities
            .Where(f => f.Category != FacilityCategory.Room)
            .Select(f => $"{f.Id} ({f.Name})")
            .ToList();

        if (invalidFacilities.Count > 0)
        {
            return ServiceResult<IReadOnlyList<Facility>>.Failure(
                $"Only Room-category facilities can be assigned to a room: {string.Join(", ", invalidFacilities)}.",
                ServiceErrorType.Validation);
        }

        return ServiceResult<IReadOnlyList<Facility>>.Success(facilities);
    }

    private Room BuildRoomEntity(
        Guid kostId,
        CreateRoomRequestDto request,
        DateTime timestamp,
        IReadOnlyList<int> distinctFacilityIds)
    {
        var room = mapper.Map<Room>(request);
        room.Id = Guid.NewGuid();
        room.KostId = kostId;
        room.CreatedAt = timestamp;
        room.UpdatedAt = null;

        foreach (var imageDto in request.Images)
        {
            var image = mapper.Map<RoomImage>(imageDto);
            image.Id = Guid.NewGuid();
            image.RoomId = room.Id;
            room.Images.Add(image);
        }

        foreach (var facilityId in distinctFacilityIds)
        {
            room.RoomFacilities.Add(new RoomFacility
            {
                RoomId = room.Id,
                FacilityId = facilityId
            });
        }

        return room;
    }

    private RoomDetailResponseDto BuildResponseDto(
        Room room,
        IReadOnlyList<Facility> facilities)
    {
        var mappedFacilities = mapper.Map<IReadOnlyList<RoomFacilityItemDto>>(facilities);

        return mapper.Map<RoomDetailResponseDto>(room) with
        {
            Facilities = mappedFacilities
        };
    }
}
