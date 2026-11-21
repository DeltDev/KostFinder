using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using KostFinder.Application.Common.Helpers;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Files;
using KostFinder.Application.DTOs.Rooms;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Services;

public class RoomService(
    IValidator<CreateRoomRequestDto> createValidator,
    IValidator<UpdateRoomRequestDto> updateValidator,
    IValidator<UpdateRoomAvailabilityRequestDto> updateAvailabilityValidator,
    IKostRepository kostRepository,
    IRoomRepository roomRepository,
    IFacilityRepository facilityRepository,
    ICurrentUserService currentUserService,
    IFileStorageService fileStorageService,
    IMapper mapper
) : IRoomService
{
    private const string RoomImageStorageCategory = "rooms";
    public async Task<ServiceResult<RoomDetailResponseDto>> CreateAsync(
        CreateRoomRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var validationFailure = ValidateDto<RoomDetailResponseDto>(
            await createValidator.ValidateAsync(request, cancellationToken));
        if (validationFailure is not null)
        {
            return validationFailure;
        }

        var callerAccess = ValidateCaller(
            "Authentication is required to create a room.",
            "You do not have permission to create a room.");
        if (!callerAccess.IsSuccess)
        {
            return ServiceResult<RoomDetailResponseDto>.Failure(
                callerAccess.Message ?? "Operation failed.",
                callerAccess.ErrorType,
                callerAccess.Errors);
        }

        var (currentUserId, isPrivileged) = callerAccess.Data;

        var accessValidation = await ValidateParentKostAccessAsync(request.KostId, currentUserId, isPrivileged, cancellationToken);
        if (!accessValidation.IsSuccess)
        {
            return ServiceResult<RoomDetailResponseDto>.Failure(
                accessValidation.Message ?? "Operation failed.",
                accessValidation.ErrorType,
                accessValidation.Errors);
        }

        var normalizedName = request.Name.Trim();
        var duplicateNameExists = await roomRepository.ExistsByNameAsync(request.KostId, normalizedName, cancellationToken);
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
                facilityValidation.Message ?? "Operation failed.",
                facilityValidation.ErrorType,
                facilityValidation.Errors);
        }

        var imagePromotion = await PromoteRoomImagesAsync(request.Images, cancellationToken);
        if (!imagePromotion.IsSuccess)
        {
            return ServiceResult<RoomDetailResponseDto>.Failure(
                imagePromotion.Message ?? "Operation failed.",
                imagePromotion.ErrorType,
                imagePromotion.Errors);
        }

        var now = DateTime.UtcNow;
        var room = BuildRoomEntity(request, imagePromotion.Data!, now, distinctFacilityIds);

        try
        {
            await roomRepository.AddAsync(room, currentUserId, cancellationToken);
        }
        catch
        {
            // The row never reached the database, so the promoted files belong back in temp staging.
            await RestoreRoomImagesAsync(imagePromotion.Data!);
            throw;
        }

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

    public async Task<ServiceResult<RoomDetailResponseDto>> UpdateAvailabilityAsync(
        Guid id,
        UpdateRoomAvailabilityRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (id == Guid.Empty)
        {
            return ServiceResult<RoomDetailResponseDto>.Failure(
                "Room ID is required.",
                ServiceErrorType.Validation);
        }

        var validationFailure = ValidateDto<RoomDetailResponseDto>(
            await updateAvailabilityValidator.ValidateAsync(request, cancellationToken));
        if (validationFailure is not null)
        {
            return validationFailure;
        }

        var access = await LoadAuthorizedRoomAsync(
            id,
            "Authentication is required to update room availability.",
            "You do not have permission to update room availability.",
            "You do not have permission to update availability for this room.",
            cancellationToken);
        if (!access.IsSuccess)
        {
            return ServiceResult<RoomDetailResponseDto>.Failure(
                access.Message ?? "Operation failed.",
                access.ErrorType,
                access.Errors);
        }

        var updated = await roomRepository.UpdateAvailabilityAsync(
            id,
            request.AvailableRooms,
            DateTime.UtcNow,
            cancellationToken);
        if (!updated)
        {
            return ServiceResult<RoomDetailResponseDto>.Failure(
                $"Room '{id}' was not found.",
                ServiceErrorType.NotFound);
        }

        var hydratedRoom = await roomRepository.GetByIdWithDetailsAsync(id, cancellationToken);
        if (hydratedRoom is null)
        {
            return ServiceResult<RoomDetailResponseDto>.Failure(
                $"Room '{id}' was not found.",
                ServiceErrorType.NotFound);
        }

        return ServiceResult<RoomDetailResponseDto>.Success(
            mapper.Map<RoomDetailResponseDto>(hydratedRoom),
            "Room availability updated successfully.");
    }

    public async Task<ServiceResult<RoomDetailResponseDto>> UpdateAsync(
        Guid id,
        UpdateRoomRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (id == Guid.Empty)
        {
            return ServiceResult<RoomDetailResponseDto>.Failure(
                "Room ID is required.",
                ServiceErrorType.Validation);
        }

        var validationFailure = ValidateDto<RoomDetailResponseDto>(
            await updateValidator.ValidateAsync(request, cancellationToken));
        if (validationFailure is not null)
        {
            return validationFailure;
        }

        var access = await LoadAuthorizedRoomAsync(
            id,
            "Authentication is required to update a room.",
            "You do not have permission to update a room.",
            "You do not have permission to update this room.",
            cancellationToken);
        if (!access.IsSuccess)
        {
            return ServiceResult<RoomDetailResponseDto>.Failure(
                access.Message ?? "Operation failed.",
                access.ErrorType,
                access.Errors);
        }

        var (existingRoom, currentUserId) = access.Data;

        var normalizedName = request.Name.Trim();
        var duplicateNameExists = await roomRepository.ExistsByNameAsync(
            existingRoom.KostId,
            normalizedName,
            id,
            cancellationToken);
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
                facilityValidation.Message ?? "Operation failed.",
                facilityValidation.ErrorType,
                facilityValidation.Errors);
        }

        var imagePromotion = await PromoteRoomImagesAsync(request.Images, cancellationToken);
        if (!imagePromotion.IsSuccess)
        {
            return ServiceResult<RoomDetailResponseDto>.Failure(
                imagePromotion.Message ?? "Operation failed.",
                imagePromotion.ErrorType,
                imagePromotion.Errors);
        }

        var updatedRoom = mapper.Map<Room>(request);
        updatedRoom.Id = id;
        updatedRoom.KostId = existingRoom.KostId;
        updatedRoom.UpdatedAt = DateTime.UtcNow;
        PopulateImagesAndFacilities(updatedRoom, imagePromotion.Data!, distinctFacilityIds);

        var persisted = false;
        try
        {
            persisted = await roomRepository.UpdateAsync(updatedRoom, currentUserId, cancellationToken);
        }
        finally
        {
            if (!persisted)
            {
                // The update did not reach the database, so the promoted files belong back in temp staging.
                await RestoreRoomImagesAsync(imagePromotion.Data!);
            }
        }

        if (!persisted)
        {
            return ServiceResult<RoomDetailResponseDto>.Failure(
                $"Room '{id}' was not found.",
                ServiceErrorType.NotFound);
        }

        var hydratedRoom = await roomRepository.GetByIdWithDetailsAsync(id, cancellationToken);
        if (hydratedRoom is null)
        {
            return ServiceResult<RoomDetailResponseDto>.Failure(
                $"Room '{id}' was not found.",
                ServiceErrorType.NotFound);
        }

        return ServiceResult<RoomDetailResponseDto>.Success(
            mapper.Map<RoomDetailResponseDto>(hydratedRoom),
            "Room updated successfully.");
    }

    public async Task<ServiceResult<bool>> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
        {
            return ServiceResult<bool>.Failure(
                "Room ID is required.",
                ServiceErrorType.Validation);
        }

        var access = await LoadAuthorizedRoomAsync(
            id,
            "Authentication is required to delete a room.",
            "You do not have permission to delete a room.",
            "You do not have permission to delete this room.",
            cancellationToken);
        if (!access.IsSuccess)
        {
            return ServiceResult<bool>.Failure(
                access.Message ?? "Operation failed.",
                access.ErrorType,
                access.Errors);
        }

        var (_, currentUserId) = access.Data;
        var deleted = await roomRepository.DeleteAsync(id, currentUserId, DateTime.UtcNow, cancellationToken);
        if (!deleted)
        {
            return ServiceResult<bool>.Failure(
                $"Room '{id}' was not found.",
                ServiceErrorType.NotFound);
        }

        return ServiceResult<bool>.Success(true, "Room deleted successfully.");
    }

    private ServiceResult<(Guid UserId, bool IsPrivileged)> ValidateCaller(
        string unauthenticatedMessage,
        string forbiddenRoleMessage)
    {
        if (!currentUserService.IsAuthenticated || currentUserService.UserId is null)
        {
            return ServiceResult<(Guid UserId, bool IsPrivileged)>.Failure(
                unauthenticatedMessage,
                ServiceErrorType.Unauthorized);
        }

        var isPrivileged = currentUserService.IsInRole(nameof(UserRole.Admin))
            || currentUserService.IsInRole(nameof(UserRole.HumanResources));

        if (!isPrivileged && !currentUserService.IsInRole(nameof(UserRole.KostOwner)))
        {
            return ServiceResult<(Guid UserId, bool IsPrivileged)>.Failure(
                forbiddenRoleMessage,
                ServiceErrorType.Forbidden);
        }

        return ServiceResult<(Guid UserId, bool IsPrivileged)>.Success((currentUserService.UserId.Value, isPrivileged));
    }

    private async Task<ServiceResult<(Room Room, Guid UserId)>> LoadAuthorizedRoomAsync(
        Guid id,
        string unauthenticatedMessage,
        string forbiddenRoleMessage,
        string forbiddenOwnerMessage,
        CancellationToken cancellationToken)
    {
        var callerAccess = ValidateCaller(unauthenticatedMessage, forbiddenRoleMessage);
        if (!callerAccess.IsSuccess)
        {
            return ServiceResult<(Room Room, Guid UserId)>.Failure(
                callerAccess.Message ?? "Operation failed.",
                callerAccess.ErrorType,
                callerAccess.Errors);
        }

        var (currentUserId, isPrivileged) = callerAccess.Data;

        var room = await roomRepository.GetByIdWithKostAsync(id, cancellationToken);
        if (room is null || room.Kost is null)
        {
            return ServiceResult<(Room Room, Guid UserId)>.Failure(
                $"Room '{id}' was not found.",
                ServiceErrorType.NotFound);
        }

        if (!isPrivileged && room.Kost.OwnerId != currentUserId)
        {
            return ServiceResult<(Room Room, Guid UserId)>.Failure(
                forbiddenOwnerMessage,
                ServiceErrorType.Forbidden);
        }

        return ServiceResult<(Room Room, Guid UserId)>.Success((room, currentUserId));
    }

    private async Task<ServiceResult<KostProperty>> ValidateParentKostAccessAsync(
        Guid kostId,
        Guid currentUserId,
        bool isPrivileged,
        CancellationToken cancellationToken)
    {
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

    private Task RestoreRoomImagesAsync(IReadOnlyList<CreateRoomImageDto> images)
    {
        return ImagePromotionHelper.RestoreAsync(
            fileStorageService,
            RoomImageStorageCategory,
            images,
            i => new ImagePathPairDto(i.ImagePath, i.ThumbnailPath));
    }

    private Task<ServiceResult<IReadOnlyList<CreateRoomImageDto>>> PromoteRoomImagesAsync(
        IReadOnlyList<CreateRoomImageDto> images,
        CancellationToken cancellationToken) =>
        ImagePromotionHelper.PromoteAsync(
            fileStorageService,
            RoomImageStorageCategory,
            images,
            i => new ImagePathPairDto(i.ImagePath.Trim(), i.ThumbnailPath.Trim()),
            (dto, promoted) => new CreateRoomImageDto
            {
                ImagePath = promoted.ImagePath,
                ThumbnailPath = promoted.ThumbnailPath,
                Caption = dto.Caption,
                DisplayOrder = dto.DisplayOrder
            },
            cancellationToken);

    private Room BuildRoomEntity(
        CreateRoomRequestDto request,
        IReadOnlyList<CreateRoomImageDto> promotedImages,
        DateTime timestamp,
        IReadOnlyList<int> distinctFacilityIds)
    {
        var room = mapper.Map<Room>(request);
        room.Id = Guid.NewGuid();
        room.KostId = request.KostId;
        room.CreatedAt = timestamp;
        room.UpdatedAt = null;
        PopulateImagesAndFacilities(room, promotedImages, distinctFacilityIds);
        return room;
    }

    private void PopulateImagesAndFacilities(
        Room room,
        IReadOnlyList<CreateRoomImageDto> images,
        IReadOnlyList<int> distinctFacilityIds)
    {
        foreach (var imageDto in images)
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

    private static ServiceResult<T>? ValidateDto<T>(ValidationResult validationResult)
    {
        return validationResult.IsValid
            ? null
            : ServiceResult<T>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                validationResult.Errors.Select(e => e.ErrorMessage).Distinct());
    }
}
