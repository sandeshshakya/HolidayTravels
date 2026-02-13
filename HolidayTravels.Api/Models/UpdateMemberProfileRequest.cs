using System.ComponentModel.DataAnnotations;

namespace HolidayTravels.Api.Models;

public class UpdateMemberProfileRequest
{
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
