using HolidayTravels.Data.Models;

namespace HolidayTravels.Data.Repositories;

public interface IResortImageRepository : IRepository<ResortImage>
{
    Task<IEnumerable<ResortImage>> GetImagesByResortIdAsync(Guid resortId);
    Task<ResortImage?> GetPrimaryImageAsync(Guid resortId);
    Task<bool> ImageExistsAsync(Guid id);
}
