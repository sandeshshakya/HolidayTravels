using HolidayTravels.Data.Models;

namespace HolidayTravels.Data.Repositories;

public interface IStaffRepository : IRepository<Staff>
{
    Task<Staff?> GetByUserIdAsync(Guid userId);
    Task<Staff?> GetStaffWithUserAsync(Guid staffId);
    Task<Staff?> GetStaffByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
}
