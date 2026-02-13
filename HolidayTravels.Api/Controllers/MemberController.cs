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
public class MemberController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IMemberService _memberService;
    private readonly ILogger<MemberController> _logger;

    public MemberController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IMemberService memberService,
        ILogger<MemberController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _memberService = memberService;
        _logger = logger;
    }

    /// <summary>
    /// Register a new member
    /// </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterMemberRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse(
                "Invalid request",
                ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
        }

        var result = await _memberService.RegisterMemberAsync(request);
        
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Login a member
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
            return Unauthorized(new LoginResponse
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
            var profileResult = await _memberService.GetMemberProfileAsync(user.Id);
            
            return Ok(new LoginResponse
            {
                Success = true,
                Message = "Login successful",
                Profile = profileResult.Data
            });
        }

        if (result.IsLockedOut)
        {
            return Unauthorized(new LoginResponse
            {
                Success = false,
                Message = "Account is locked due to multiple failed login attempts"
            });
        }

        if (result.IsNotAllowed)
        {
            return Unauthorized(new LoginResponse
            {
                Success = false,
                Message = "Account is not allowed to login. Please confirm your email."
            });
        }

        return Unauthorized(new LoginResponse
        {
            Success = false,
            Message = "Invalid email or password"
        });
    }

    /// <summary>
    /// Logout the current member
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return Ok(ApiResponse<object>.SuccessResponse(null, "Logged out successfully"));
    }

    /// <summary>
    /// Request a password reset link
    /// </summary>
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<ActionResult<ForgotPasswordResponse>> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var response = await _memberService.ForgotPasswordAsync(request);
        return Ok(response);
    }

    /// <summary>
    /// Reset password using the reset token
    /// </summary>
    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<ActionResult<ResetPasswordResponse>> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var response = await _memberService.ResetPasswordAsync(request);

        if (response.Success)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    /// <summary>
    /// Get current member's profile
    /// </summary>
    [HttpGet("profile")]
    [Authorize(Roles = "Member")]
    public async Task<IActionResult> GetProfile()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
        {
            return Unauthorized(ApiResponse<object>.ErrorResponse("User not authenticated"));
        }

        var result = await _memberService.GetMemberProfileAsync(userGuid);
        
        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Update current member's profile
    /// </summary>
    [HttpPut("profile")]
    [Authorize(Roles = "Member")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateMemberProfileRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse(
                "Invalid request",
                ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
        {
            return Unauthorized(ApiResponse<object>.ErrorResponse("User not authenticated"));
        }

        var result = await _memberService.UpdateMemberProfileAsync(userGuid, request);
        
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Delete current member's account
    /// </summary>
    [HttpDelete("profile")]
    [Authorize(Roles = "Member")]
    public async Task<IActionResult> DeleteAccount()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
        {
            return Unauthorized(ApiResponse<object>.ErrorResponse("User not authenticated"));
        }

        var result = await _memberService.DeleteMemberAsync(userGuid);
        
        if (!result.Success)
        {
            return BadRequest(result);
        }

        await _signInManager.SignOutAsync();
        return Ok(result);
    }

    /// <summary>
    /// Get member by ID (Admin only)
    /// </summary>
    [HttpGet("{memberId}")]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> GetMemberById(Guid memberId)
    {
        var result = await _memberService.GetMemberProfileAsync(memberId);
        
        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    
}
