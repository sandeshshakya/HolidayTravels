using HolidayTravels.Api.Models;

namespace HolidayTravels.Api.Services;

public interface IResortImageService
{
    Task<ApiResponse<ResortImageResponse>> UploadImageAsync(Guid resortId, UploadResortImageRequest request);
    Task<ApiResponse<ResortImageResponse>> GetImageByIdAsync(Guid id);
    Task<ApiResponse<List<ResortImageResponse>>> GetImagesByResortIdAsync(Guid resortId);
    Task<ApiResponse<ResortImageResponse>> UpdateImageAsync(Guid id, UpdateResortImageRequest request);
    Task<ApiResponse<bool>> DeleteImageAsync(Guid id);
    Task<ApiResponse<ResortImageResponse>> SetPrimaryImageAsync(Guid id);
}
