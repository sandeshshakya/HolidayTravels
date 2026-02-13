using HolidayTravels.Data.Context;
using HolidayTravels.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace HolidayTravels.Data.Repositories;

public class MemberRepository : Repository<Member>, IMemberRepository
{
    public MemberRepository(HolidayTravelsContext context) : base(context)
    {
    }

    public async Task<Member?> GetByUserIdAsync(Guid userId)
    {
        return await _dbSet
            .Include(m => m.User)
            .FirstOrDefaultAsync(m => m.UserId == userId);
    }

    public async Task<Member?> GetMemberWithUserAsync(Guid memberId)
    {
        return await _dbSet
            .Include(m => m.User)
            .FirstOrDefaultAsync(m => m.Id == memberId);
    }

    public async Task<Member?> GetMemberByEmailAsync(string email)
    {
        return await _dbSet
            .Include(m => m.User)
            .FirstOrDefaultAsync(m => m.User.Email == email);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.AspNetUsers
            .AnyAsync(u => u.Email == email);
    }
}
