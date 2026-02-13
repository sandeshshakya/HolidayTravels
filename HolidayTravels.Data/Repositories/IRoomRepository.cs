using HolidayTravels.Data.Models;

namespace HolidayTravels.Data.Repositories;

public interface IRoomRepository : IRepository<Room>
{
    Task<IEnumerable<Room>> GetRoomsByResortIdAsync(Guid resortId);
    Task<Room?> GetRoomWithResortAsync(Guid id);
    Task<bool> RoomExistsAsync(Guid id);
}
