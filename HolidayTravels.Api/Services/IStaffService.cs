using HolidayTravels.Api.Models;

namespace HolidayTravels.Api.Services;

public interface IStaffService
{
    Task<ApiResponse<StaffProfileResponse>> RegisterStaffAsync(RegisterStaffRequest request);
    Task<ApiResponse<StaffProfileResponse>> GetStaffProfileAsync(Guid userId);
    Task<ApiResponse<bool>> DeleteStaffAsync(Guid userId);
    Task<ForgotPasswordResponse> ForgotPasswordAsync(ForgotPasswordRequest request);
    Task<ResetPasswordResponse> ResetPasswordAsync(ResetPasswordRequest request);
}
