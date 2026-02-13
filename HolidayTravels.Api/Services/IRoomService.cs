using HolidayTravels.Api.Models;

namespace HolidayTravels.Api.Services;

public interface IRoomService
{
    Task<ApiResponse<RoomResponse>> CreateRoomAsync(Guid resortId, CreateRoomRequest request);
    Task<ApiResponse<RoomResponse>> GetRoomByIdAsync(Guid id);
    Task<ApiResponse<List<RoomResponse>>> GetRoomsByResortIdAsync(Guid resortId);
    Task<ApiResponse<RoomResponse>> UpdateRoomAsync(Guid id, UpdateRoomRequest request);
    Task<ApiResponse<bool>> DeleteRoomAsync(Guid id);
}
