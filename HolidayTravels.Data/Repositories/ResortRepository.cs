using HolidayTravels.Data.Context;
using HolidayTravels.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace HolidayTravels.Data.Repositories;

public class ResortRepository : Repository<Resort>, IResortRepository
{
    public ResortRepository(HolidayTravelsContext context) : base(context)
    {
    }

    public async Task<Resort?> GetResortWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Include(r => r.Address)
            .Include(r => r.Rooms)
            .Include(r => r.ResortImages.OrderBy(i => i.SortOrder))
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<IEnumerable<Resort>> GetAllResortsWithDetailsAsync()
    {
        return await _dbSet
            .Include(r => r.Address)
            .Include(r => r.Rooms)
            .Include(r => r.ResortImages.OrderBy(i => i.SortOrder))
            .ToListAsync();
    }

    public async Task<IEnumerable<Resort>> SearchResortsAsync(string searchTerm)
    {
        var lowerSearchTerm = searchTerm.ToLower();
        
        return await _dbSet
            .Include(r => r.Address)
            .Include(r => r.Rooms)
            .Include(r => r.ResortImages.OrderBy(i => i.SortOrder))
            .Where(r => r.Name.ToLower().Contains(lowerSearchTerm) ||
                       r.Description.ToLower().Contains(lowerSearchTerm) ||
                       r.Address.Suburb.ToLower().Contains(lowerSearchTerm) ||
                       r.Address.State.ToLower().Contains(lowerSearchTerm) ||
                       r.Address.Country.ToLower().Contains(lowerSearchTerm))
            .ToListAsync();
    }

    public async Task<bool> ResortExistsAsync(Guid id)
    {
        return await _dbSet.AnyAsync(r => r.Id == id);
    }
}
