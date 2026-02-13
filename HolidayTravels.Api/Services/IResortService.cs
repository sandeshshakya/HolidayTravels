using HolidayTravels.Api.Models;

namespace HolidayTravels.Api.Services;

public interface IResortService
{
    Task<ApiResponse<ResortResponse>> CreateResortAsync(CreateResortRequest request);
    Task<ApiResponse<ResortResponse>> GetResortByIdAsync(Guid id);
    Task<ApiResponse<List<ResortResponse>>> GetAllResortsAsync();
    Task<ApiResponse<List<ResortResponse>>> SearchResortsAsync(string searchTerm);
    Task<ApiResponse<ResortResponse>> UpdateResortAsync(Guid id, UpdateResortRequest request);
    Task<ApiResponse<bool>> DeleteResortAsync(Guid id);
}
