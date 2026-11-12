using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Rooms;

namespace KostFinder.Application.Interfaces.Services;

public interface IRoomService
{
    Task<ServiceResult<RoomDetailResponseDto>> CreateAsync(
        Guid kostId,
        CreateRoomRequestDto request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<RoomDetailResponseDto>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
