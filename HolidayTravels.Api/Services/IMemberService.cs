using HolidayTravels.Api.Auth;
using HolidayTravels.Api.Models;
using HolidayTravels.Data.Models;

namespace HolidayTravels.Api.Services;

public interface IMemberService
{
    Task<ApiResponse<MemberProfileResponse>> RegisterMemberAsync(RegisterMemberRequest request);
    Task<ApiResponse<MemberProfileResponse>> GetMemberProfileAsync(Guid userId);
    Task<ApiResponse<MemberProfileResponse>> UpdateMemberProfileAsync(Guid userId, UpdateMemberProfileRequest request);
    Task<ApiResponse<bool>> DeleteMemberAsync(Guid userId);
    Task<ForgotPasswordResponse> ForgotPasswordAsync(ForgotPasswordRequest request);
    Task<ResetPasswordResponse> ResetPasswordAsync(ResetPasswordRequest request);
}
