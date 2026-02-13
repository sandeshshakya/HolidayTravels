using HolidayTravels.Data.Models;

namespace HolidayTravels.Data.Repositories;

public interface IAddressRepository : IRepository<Address>
{
    Task<bool> AddressExistsAsync(Guid id);
}
