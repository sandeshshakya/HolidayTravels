using HolidayTravels.Api.Auth;
using HolidayTravels.Api.Constants;
using HolidayTravels.Api.Models;
using HolidayTravels.Data.Models;
using HolidayTravels.Data.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace HolidayTravels.Api.Services;

public class StaffService : IStaffService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IStaffRepository _staffRepository;
    private readonly IEmailService _emailService;
    private readonly ILogger<StaffService> _logger;
    private readonly IConfiguration _configuration;

    public StaffService(
        UserManager<ApplicationUser> userManager,
        IStaffRepository staffRepository,
        IEmailService emailService,
        ILogger<StaffService> logger,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _staffRepository = staffRepository;
        _emailService = emailService;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<ApiResponse<StaffProfileResponse>> RegisterStaffAsync(RegisterStaffRequest request)
    {
        try
        {
            // Check if email already exists
            if (await _staffRepository.EmailExistsAsync(request.Email))
            {
                return ApiResponse<StaffProfileResponse>.ErrorResponse(
                    "Email already exists",
                    new List<string> { "A user with this email already exists." });
            }

            // Create Identity user
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                EmailConfirmed = false
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                return ApiResponse<StaffProfileResponse>.ErrorResponse(
                    "Failed to create user account",
                    result.Errors.Select(e => e.Description).ToList());
            }

            // Add user to Staff role
            var roleAssignResult = await _userManager.AddToRoleAsync(user, Roles.Staff);
            if (!roleAssignResult.Succeeded)
            {
                // Rollback user creation
                await _userManager.DeleteAsync(user);
                return ApiResponse<StaffProfileResponse>.ErrorResponse(
                    "Failed to assign staff role",
                    roleAssignResult.Errors.Select(e => e.Description).ToList());
            }

            // Create Staff entity with 1-1 relationship
            var staff = new Staff
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                CreatedOn = DateTime.UtcNow
            };

            try
            {
                await _staffRepository.AddAsync(staff);
            }
            catch (Exception ex)
            {
                // Rollback user creation
                await _userManager.DeleteAsync(user);
                _logger.LogError(ex, "Failed to create staff profile for user {UserId}", user.Id);
                return ApiResponse<StaffProfileResponse>.ErrorResponse(
                    "Failed to create staff profile",
                    new List<string> { ex.Message });
            }

            var profile = MapToProfileResponse(staff, user);
            return ApiResponse<StaffProfileResponse>.SuccessResponse(
                profile,
                "Staff registered successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during staff registration");
            return ApiResponse<StaffProfileResponse>.ErrorResponse(
                "An error occurred during registration",
                new List<string> { ex.Message });
        }
    }

    public async Task<ApiResponse<StaffProfileResponse>> GetStaffProfileAsync(Guid userId)
    {
        try
        {
            var staff = await _staffRepository.GetByUserIdAsync(userId);
            if (staff == null)
            {
                return ApiResponse<StaffProfileResponse>.ErrorResponse(
                    "Staff not found",
                    new List<string> { "No staff profile found for this user." });
            }

            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return ApiResponse<StaffProfileResponse>.ErrorResponse(
                    "User not found",
                    new List<string> { "User account not found." });
            }

            var profile = MapToProfileResponse(staff, user);
            return ApiResponse<StaffProfileResponse>.SuccessResponse(profile);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving staff profile for user {UserId}", userId);
            return ApiResponse<StaffProfileResponse>.ErrorResponse(
                "Failed to retrieve staff profile",
                new List<string> { ex.Message });
        }
    }

    public async Task<ApiResponse<bool>> DeleteStaffAsync(Guid userId)
    {
        try
        {
            var staff = await _staffRepository.GetByUserIdAsync(userId);
            if (staff == null)
            {
                return ApiResponse<bool>.ErrorResponse(
                    "Staff not found",
                    new List<string> { "No staff profile found for this user." });
            }

            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return ApiResponse<bool>.ErrorResponse(
                    "User not found",
                    new List<string> { "User account not found." });
            }

            // Delete staff first (due to FK constraint)
            await _staffRepository.DeleteAsync(staff);

            // Delete user account
            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                return ApiResponse<bool>.ErrorResponse(
                    "Failed to delete user account",
                    result.Errors.Select(e => e.Description).ToList());
            }

            return ApiResponse<bool>.SuccessResponse(true, "Staff deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting staff for user {UserId}", userId);
            return ApiResponse<bool>.ErrorResponse(
                "Failed to delete staff",
                new List<string> { ex.Message });
        }
    }

    public async Task<ForgotPasswordResponse> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        // Don't reveal if user exists or not for security reasons
        if (user == null)
        {
            _logger.LogWarning("Password reset requested for non-existent email: {Email}", request.Email);
            return new ForgotPasswordResponse
            {
                Message = "If your email exists in our system, you will receive a password reset link shortly."
            };
        }

        // Verify user is staff
        var isStaff = await _userManager.IsInRoleAsync(user, Roles.Staff);
        if (!isStaff)
        {
            _logger.LogWarning("Password reset requested for non-staff email: {Email}", request.Email);
            return new ForgotPasswordResponse
            {
                Message = "If your email exists in our system, you will receive a password reset link shortly."
            };
        }

        // Generate password reset token
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        // Encode the token for URL
        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

        // Build the callback URL (adjust based on your frontend)
        var baseUrl = _configuration["AppSettings:ClientUrl"] ?? "https://localhost:5001";
        var callbackUrl = $"{baseUrl}/staff/reset-password?email={Uri.EscapeDataString(request.Email)}&token={encodedToken}";

        // Send email
        await _emailService.SendPasswordResetEmailAsync(request.Email, encodedToken, callbackUrl);

        _logger.LogInformation("Password reset email sent to staff {Email}", request.Email);

        return new ForgotPasswordResponse
        {
            Message = "If your email exists in our system, you will receive a password reset link shortly."
        };
    }

    public async Task<ResetPasswordResponse> ResetPasswordAsync(ResetPasswordRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null)
        {
            _logger.LogWarning("Password reset attempted for non-existent email: {Email}", request.Email);
            return new ResetPasswordResponse
            {
                Success = false,
                Message = "Failed to reset password. The reset link may be invalid or expired."
            };
        }

        // Verify user is staff
        var isStaff = await _userManager.IsInRoleAsync(user, Roles.Staff);
        if (!isStaff)
        {
            _logger.LogWarning("Password reset attempted for non-staff email: {Email}", request.Email);
            return new ResetPasswordResponse
            {
                Success = false,
                Message = "Failed to reset password. The reset link may be invalid or expired."
            };
        }

        try
        {
            // Decode the token from URL
            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(request.Token));

            // Reset the password
            var result = await _userManager.ResetPasswordAsync(user, decodedToken, request.NewPassword);

            if (result.Succeeded)
            {
                _logger.LogInformation("Password successfully reset for staff {Email}", request.Email);
                return new ResetPasswordResponse
                {
                    Success = true,
                    Message = "Your password has been reset successfully."
                };
            }

            _logger.LogWarning(
                "Password reset failed for staff {Email}: {Errors}",
                request.Email,
                string.Join(", ", result.Errors.Select(e => e.Description)));

            return new ResetPasswordResponse
            {
                Success = false,
                Message = "Failed to reset password. The reset link may be invalid or expired."
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resetting password for staff {Email}", request.Email);
            return new ResetPasswordResponse
            {
                Success = false,
                Message = "An error occurred while resetting your password."
            };
        }
    }

    private StaffProfileResponse MapToProfileResponse(Staff staff, ApplicationUser user)
    {
        return new StaffProfileResponse
        {
            Id = staff.Id,
            UserId = staff.UserId,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            CreatedOn = staff.CreatedOn,
            EmailConfirmed = user.EmailConfirmed,
            PhoneNumberConfirmed = user.PhoneNumberConfirmed
        };
    }
}
