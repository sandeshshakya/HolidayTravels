using HolidayTravels.Api.Auth;
using HolidayTravels.Api.Constants;
using HolidayTravels.Api.Models;
using HolidayTravels.Data.Models;
using HolidayTravels.Data.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace HolidayTravels.Api.Services;

public class MemberService : IMemberService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMemberRepository _memberRepository;
    private readonly IEmailService _emailService;
    private readonly ILogger<MemberService> _logger;
    private readonly IConfiguration _configuration;

    public MemberService(
        UserManager<ApplicationUser> userManager,
        IMemberRepository memberRepository,
        IEmailService emailService,
        ILogger<MemberService> logger,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _memberRepository = memberRepository;
        _emailService = emailService;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<ApiResponse<MemberProfileResponse>> RegisterMemberAsync(RegisterMemberRequest request)
    {
        try
        {
            // Check if email already exists
            if (await _memberRepository.EmailExistsAsync(request.Email))
            {
                return ApiResponse<MemberProfileResponse>.ErrorResponse(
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
                return ApiResponse<MemberProfileResponse>.ErrorResponse(
                    "Failed to create user account",
                    result.Errors.Select(e => e.Description).ToList());
            }

            // Add user to Member role (role guaranteed to exist by DatabaseSeeder)
            var roleAssignResult = await _userManager.AddToRoleAsync(user, Roles.Member);
            if (!roleAssignResult.Succeeded)
            {
                // Rollback user creation
                await _userManager.DeleteAsync(user);
                return ApiResponse<MemberProfileResponse>.ErrorResponse(
                    "Failed to assign member role",
                    roleAssignResult.Errors.Select(e => e.Description).ToList());
            }

            // Create Member entity with 1-1 relationship
            var member = new Member
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Dob = request.DateOfBirth,
                CreatedOn = DateTime.UtcNow
            };

            try
            {
                await _memberRepository.AddAsync(member);
            }
            catch (Exception ex)
            {
                // Rollback user creation
                await _userManager.DeleteAsync(user);
                _logger.LogError(ex, "Failed to create member profile for user {UserId}", user.Id);
                return ApiResponse<MemberProfileResponse>.ErrorResponse(
                    "Failed to create member profile",
                    new List<string> { ex.Message });
            }

            var profile = MapToProfileResponse(member, user);
            return ApiResponse<MemberProfileResponse>.SuccessResponse(
                profile,
                "Member registered successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during member registration");
            return ApiResponse<MemberProfileResponse>.ErrorResponse(
                "An error occurred during registration",
                new List<string> { ex.Message });
        }
    }

    public async Task<ApiResponse<MemberProfileResponse>> GetMemberProfileAsync(Guid userId)
    {
        try
        {
            var member = await _memberRepository.GetByUserIdAsync(userId);
            if (member == null)
            {
                return ApiResponse<MemberProfileResponse>.ErrorResponse(
                    "Member not found",
                    new List<string> { "No member profile found for this user." });
            }

            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return ApiResponse<MemberProfileResponse>.ErrorResponse(
                    "User not found",
                    new List<string> { "User account not found." });
            }

            var profile = MapToProfileResponse(member, user);
            return ApiResponse<MemberProfileResponse>.SuccessResponse(profile);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving member profile for user {UserId}", userId);
            return ApiResponse<MemberProfileResponse>.ErrorResponse(
                "Failed to retrieve member profile",
                new List<string> { ex.Message });
        }
    }

    public async Task<ApiResponse<MemberProfileResponse>> UpdateMemberProfileAsync(
        Guid userId, 
        UpdateMemberProfileRequest request)
    {
        try
        {
            var member = await _memberRepository.GetByUserIdAsync(userId);
            if (member == null)
            {
                return ApiResponse<MemberProfileResponse>.ErrorResponse(
                    "Member not found",
                    new List<string> { "No member profile found for this user." });
            }

            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return ApiResponse<MemberProfileResponse>.ErrorResponse(
                    "User not found",
                    new List<string> { "User account not found." });
            }

            // Update member details
            member.FirstName = request.FirstName;
            member.LastName = request.LastName;
            member.Dob = request.DateOfBirth;

            await _memberRepository.UpdateAsync(member);

            // Update user phone number if changed
            if (user.PhoneNumber != request.PhoneNumber)
            {
                user.PhoneNumber = request.PhoneNumber;
                user.PhoneNumberConfirmed = false;
                await _userManager.UpdateAsync(user);
            }

            var profile = MapToProfileResponse(member, user);
            return ApiResponse<MemberProfileResponse>.SuccessResponse(
                profile,
                "Profile updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating member profile for user {UserId}", userId);
            return ApiResponse<MemberProfileResponse>.ErrorResponse(
                "Failed to update member profile",
                new List<string> { ex.Message });
        }
    }

    public async Task<ApiResponse<bool>> DeleteMemberAsync(Guid userId)
    {
        try
        {
            var member = await _memberRepository.GetByUserIdAsync(userId);
            if (member == null)
            {
                return ApiResponse<bool>.ErrorResponse(
                    "Member not found",
                    new List<string> { "No member profile found for this user." });
            }

            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return ApiResponse<bool>.ErrorResponse(
                    "User not found",
                    new List<string> { "User account not found." });
            }

            // Delete member first (due to FK constraint)
            await _memberRepository.DeleteAsync(member);

            // Delete user account
            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                return ApiResponse<bool>.ErrorResponse(
                    "Failed to delete user account",
                    result.Errors.Select(e => e.Description).ToList());
            }

            return ApiResponse<bool>.SuccessResponse(true, "Member deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting member for user {UserId}", userId);
            return ApiResponse<bool>.ErrorResponse(
                "Failed to delete member",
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

        // Generate password reset token
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        
        // Encode the token for URL
        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

        // Build the callback URL (adjust based on your frontend)
        var baseUrl = _configuration["AppSettings:ClientUrl"] ?? "https://localhost:5001";
        var callbackUrl = $"{baseUrl}/reset-password?email={Uri.EscapeDataString(request.Email)}&token={encodedToken}";

        // Send email
        await _emailService.SendPasswordResetEmailAsync(request.Email, encodedToken, callbackUrl);

        _logger.LogInformation("Password reset email sent to {Email}", request.Email);
        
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

        try
        {
            // Decode the token from URL
            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(request.Token));

            // Reset the password
            var result = await _userManager.ResetPasswordAsync(user, decodedToken, request.NewPassword);

            if (result.Succeeded)
            {
                _logger.LogInformation("Password successfully reset for user {Email}", request.Email);
                return new ResetPasswordResponse
                {
                    Success = true,
                    Message = "Your password has been reset successfully."
                };
            }

            _logger.LogWarning(
                "Password reset failed for {Email}: {Errors}", 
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
            _logger.LogError(ex, "Error resetting password for {Email}", request.Email);
            return new ResetPasswordResponse
            {
                Success = false,
                Message = "An error occurred while resetting your password."
            };
        }
    }

    private MemberProfileResponse MapToProfileResponse(Member member, ApplicationUser user)
    {
        return new MemberProfileResponse
        {
            Id = member.Id,
            UserId = member.UserId,
            Email = user.Email ?? string.Empty,
            FirstName = member.FirstName,
            LastName = member.LastName,
            DateOfBirth = member.Dob,
            PhoneNumber = user.PhoneNumber,
            CreatedOn = member.CreatedOn,
            EmailConfirmed = user.EmailConfirmed,
            PhoneNumberConfirmed = user.PhoneNumberConfirmed
        };
    }
}
