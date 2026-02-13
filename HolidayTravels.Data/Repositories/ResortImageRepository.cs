using HolidayTravels.Data.Context;
using HolidayTravels.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace HolidayTravels.Data.Repositories;

public class ResortImageRepository : Repository<ResortImage>, IResortImageRepository
{
    public ResortImageRepository(HolidayTravelsContext context) : base(context)
    {
    }

    public async Task<IEnumerable<ResortImage>> GetImagesByResortIdAsync(Guid resortId)
    {
        return await _dbSet
            .Where(i => i.ResortId == resortId)
            .OrderBy(i => i.SortOrder)
            .ThenByDescending(i => i.IsPrimary)
            .ToListAsync();
    }

    public async Task<ResortImage?> GetPrimaryImageAsync(Guid resortId)
    {
        return await _dbSet
            .Where(i => i.ResortId == resortId && i.IsPrimary)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> ImageExistsAsync(Guid id)
    {
        return await _dbSet.AnyAsync(i => i.Id == id);
    }
}
