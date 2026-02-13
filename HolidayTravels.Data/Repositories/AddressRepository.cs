using HolidayTravels.Data.Context;
using HolidayTravels.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace HolidayTravels.Data.Repositories;

public class AddressRepository : Repository<Address>, IAddressRepository
{
    public AddressRepository(HolidayTravelsContext context) : base(context)
    {
    }

    public async Task<bool> AddressExistsAsync(Guid id)
    {
        return await _dbSet.AnyAsync(a => a.Id == id);
    }
}
