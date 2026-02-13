using System.ComponentModel.DataAnnotations;

namespace HolidayTravels.Api.Models;

public class RegisterMemberRequest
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

    [Required]
    [MaxLength(50)]
    public required string FirstName { get; set; }

    [Required]
    [MaxLength(50)]
    public required string LastName { get; set; }

    [Required]
    public required DateOnly DateOfBirth { get; set; }

    [Phone]
    public string? PhoneNumber { get; set; }
}
