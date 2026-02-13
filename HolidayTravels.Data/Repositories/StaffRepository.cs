using HolidayTravels.Data.Context;
using HolidayTravels.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace HolidayTravels.Data.Repositories;

public class StaffRepository : Repository<Staff>, IStaffRepository
{
    public StaffRepository(HolidayTravelsContext context) : base(context)
    {
    }

    public async Task<Staff?> GetByUserIdAsync(Guid userId)
    {
        return await _dbSet
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.UserId == userId);
    }

    public async Task<Staff?> GetStaffWithUserAsync(Guid staffId)
    {
        return await _dbSet
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == staffId);
    }

    public async Task<Staff?> GetStaffByEmailAsync(string email)
    {
        return await _dbSet
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.User.Email == email);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.AspNetUsers
            .AnyAsync(u => u.Email == email);
    }
}
