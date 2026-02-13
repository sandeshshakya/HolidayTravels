using HolidayTravels.Data.Models;

namespace HolidayTravels.Data.Repositories;

public interface IResortRepository : IRepository<Resort>
{
    Task<Resort?> GetResortWithDetailsAsync(Guid id);
    Task<IEnumerable<Resort>> GetAllResortsWithDetailsAsync();
    Task<IEnumerable<Resort>> SearchResortsAsync(string searchTerm);
    Task<bool> ResortExistsAsync(Guid id);
}
