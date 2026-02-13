using System.ComponentModel.DataAnnotations;

namespace HolidayTravels.Api.Models;

public class RegisterStaffRequest
{
    [Required]
    [EmailAddress]
    public required string Email { get; set; }

    [Required]
    [MinLength(6)]
    public required string Password { get; set; }

    [Required]
    [Compare(nameof(Password))]
    public required string ConfirmPassword { get; set; }

    [Phone]
    public string? PhoneNumber { get; set; }
}
