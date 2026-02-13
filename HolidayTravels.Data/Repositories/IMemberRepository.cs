using HolidayTravels.Data.Models;

namespace HolidayTravels.Data.Repositories;

public interface IMemberRepository : IRepository<Member>
{
    Task<Member?> GetByUserIdAsync(Guid userId);
    Task<Member?> GetMemberWithUserAsync(Guid memberId);
    Task<Member?> GetMemberByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
}
