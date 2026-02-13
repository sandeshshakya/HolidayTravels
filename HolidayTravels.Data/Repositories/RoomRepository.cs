using HolidayTravels.Data.Context;
using HolidayTravels.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace HolidayTravels.Data.Repositories;

public class RoomRepository : Repository<Room>, IRoomRepository
{
    public RoomRepository(HolidayTravelsContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Room>> GetRoomsByResortIdAsync(Guid resortId)
    {
        return await _dbSet
            .Where(r => r.ResortId == resortId)
            .OrderBy(r => r.Name)
            .ToListAsync();
    }

    public async Task<Room?> GetRoomWithResortAsync(Guid id)
    {
        return await _dbSet
            .Include(r => r.Resort)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<bool> RoomExistsAsync(Guid id)
    {
        return await _dbSet.AnyAsync(r => r.Id == id);
    }
}
