using HolidayTravels.Api.Auth;
using HolidayTravels.Api.Models;
using HolidayTravels.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HolidayTravels.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StaffController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IStaffService _staffService;
    private readonly ILogger<StaffController> _logger;

    public StaffController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IStaffService staffService,
        ILogger<StaffController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _staffService = staffService;
        _logger = logger;
    }

    /// <summary>
    /// Register a new staff member
    /// </summary>
    [HttpPost("register")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Register([FromBody] RegisterStaffRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse(
                "Invalid request",
                ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
        }

        var result = await _staffService.RegisterStaffAsync(request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Login a staff member
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse(
                "Invalid request",
                ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
        }

        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            return Unauthorized(new StaffLoginResponse
            {
                Success = false,
                Message = "Invalid email or password"
            });
        }

        // Verify the user is a staff member
        var isStaff = await _userManager.IsInRoleAsync(user, "Staff");
        if (!isStaff)
        {
            return Unauthorized(new StaffLoginResponse
            {
                Success = false,
                Message = "Invalid email or password"
            });
        }

        var result = await _signInManager.PasswordSignInAsync(
            user,
            request.Password,
            request.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            var profileResult = await _staffService.GetStaffProfileAsync(user.Id);

            return Ok(new StaffLoginResponse
            {
                Success = true,
                Message = "Login successful",
                Profile = profileResult.Data
            });
        }

        if (result.IsLockedOut)
        {
            return Unauthorized(new StaffLoginResponse
            {
                Success = false,
                Message = "Account is locked due to multiple failed login attempts"
            });
        }

        if (result.IsNotAllowed)
        {
            return Unauthorized(new StaffLoginResponse
            {
                Success = false,
                Message = "Account is not allowed to login. Please confirm your email."
            });
        }

        return Unauthorized(new StaffLoginResponse
        {
            Success = false,
            Message = "Invalid email or password"
        });
    }

    /// <summary>
    /// Logout the current staff member
    /// </summary>
    [HttpPost("logout")]
    [Authorize(Roles = "Staff,Admin")]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return Ok(ApiResponse<object>.SuccessResponse(null, "Logged out successfully"));
    }

    /// <summary>
    /// Request a password reset link for staff
    /// </summary>
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<ActionResult<ForgotPasswordResponse>> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var response = await _staffService.ForgotPasswordAsync(request);
        return Ok(response);
    }

    /// <summary>
    /// Reset staff password using the reset token
    /// </summary>
    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<ActionResult<ResetPasswordResponse>> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var response = await _staffService.ResetPasswordAsync(request);

        if (response.Success)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    /// <summary>
    /// Get current staff member's profile
    /// </summary>
    [HttpGet("profile")]
    [Authorize(Roles = "Staff,Admin")]
    public async Task<IActionResult> GetProfile()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
        {
            return Unauthorized(ApiResponse<object>.ErrorResponse("User not authenticated"));
        }

        var result = await _staffService.GetStaffProfileAsync(userGuid);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Delete staff account (Admin only)
    /// </summary>
    [HttpDelete("{staffUserId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteStaff(Guid staffUserId)
    {
        var result = await _staffService.DeleteStaffAsync(staffUserId);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Get staff by ID (Admin only)
    /// </summary>
    [HttpGet("{staffUserId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetStaffById(Guid staffUserId)
    {
        var result = await _staffService.GetStaffProfileAsync(staffUserId);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }
}
