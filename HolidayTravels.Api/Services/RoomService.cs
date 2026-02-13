using HolidayTravels.Api.Models;
using HolidayTravels.Data.Models;
using HolidayTravels.Data.Repositories;

namespace HolidayTravels.Api.Services;

public class RoomService : IRoomService
{
    private readonly IRoomRepository _roomRepository;
    private readonly IResortRepository _resortRepository;
    private readonly ILogger<RoomService> _logger;

    public RoomService(
        IRoomRepository roomRepository,
        IResortRepository resortRepository,
        ILogger<RoomService> logger)
    {
        _roomRepository = roomRepository;
        _resortRepository = resortRepository;
        _logger = logger;
    }

    public async Task<ApiResponse<RoomResponse>> CreateRoomAsync(Guid resortId, CreateRoomRequest request)
    {
        try
        {
            // Verify resort exists
            if (!await _resortRepository.ResortExistsAsync(resortId))
            {
                return ApiResponse<RoomResponse>.ErrorResponse(
                    "Resort not found",
                    new List<string> { $"No resort found with ID {resortId}" });
            }

            var room = new Room
            {
                Id = Guid.NewGuid(),
                ResortId = resortId,
                Name = request.Name,
                Capacity = request.Capacity,
                PricePerNight = request.PricePerNight
            };

            await _roomRepository.AddAsync(room);

            var response = MapToRoomResponse(room);
            return ApiResponse<RoomResponse>.SuccessResponse(response, "Room created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating room for resort {ResortId}", resortId);
            return ApiResponse<RoomResponse>.ErrorResponse(
                "Failed to create room",
                new List<string> { ex.Message });
        }
    }

    public async Task<ApiResponse<RoomResponse>> GetRoomByIdAsync(Guid id)
    {
        try
        {
            var room = await _roomRepository.GetByIdAsync(id);
            
            if (room == null)
            {
                return ApiResponse<RoomResponse>.ErrorResponse(
                    "Room not found",
                    new List<string> { $"No room found with ID {id}" });
            }

            var response = MapToRoomResponse(room);
            return ApiResponse<RoomResponse>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving room {RoomId}", id);
            return ApiResponse<RoomResponse>.ErrorResponse(
                "Failed to retrieve room",
                new List<string> { ex.Message });
        }
    }

    public async Task<ApiResponse<List<RoomResponse>>> GetRoomsByResortIdAsync(Guid resortId)
    {
        try
        {
            var rooms = await _roomRepository.GetRoomsByResortIdAsync(resortId);
            var response = rooms.Select(MapToRoomResponse).ToList();
            
            return ApiResponse<List<RoomResponse>>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving rooms for resort {ResortId}", resortId);
            return ApiResponse<List<RoomResponse>>.ErrorResponse(
                "Failed to retrieve rooms",
                new List<string> { ex.Message });
        }
    }

    public async Task<ApiResponse<RoomResponse>> UpdateRoomAsync(Guid id, UpdateRoomRequest request)
    {
        try
        {
            var room = await _roomRepository.GetByIdAsync(id);
            
            if (room == null)
            {
                return ApiResponse<RoomResponse>.ErrorResponse(
                    "Room not found",
                    new List<string> { $"No room found with ID {id}" });
            }

            room.Name = request.Name;
            room.Capacity = request.Capacity;
            room.PricePerNight = request.PricePerNight;

            await _roomRepository.UpdateAsync(room);

            var response = MapToRoomResponse(room);
            return ApiResponse<RoomResponse>.SuccessResponse(response, "Room updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating room {RoomId}", id);
            return ApiResponse<RoomResponse>.ErrorResponse(
                "Failed to update room",
                new List<string> { ex.Message });
        }
    }

    public async Task<ApiResponse<bool>> DeleteRoomAsync(Guid id)
    {
        try
        {
            var room = await _roomRepository.GetByIdAsync(id);
            
            if (room == null)
            {
                return ApiResponse<bool>.ErrorResponse(
                    "Room not found",
                    new List<string> { $"No room found with ID {id}" });
            }

            await _roomRepository.DeleteAsync(room);
            return ApiResponse<bool>.SuccessResponse(true, "Room deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting room {RoomId}", id);
            return ApiResponse<bool>.ErrorResponse(
                "Failed to delete room",
                new List<string> { ex.Message });
        }
    }

    private RoomResponse MapToRoomResponse(Room room)
    {
        return new RoomResponse
        {
            Id = room.Id,
            ResortId = room.ResortId,
            Name = room.Name,
            Capacity = room.Capacity,
            PricePerNight = room.PricePerNight
        };
    }
}
