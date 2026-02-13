using System.ComponentModel.DataAnnotations;

namespace HolidayTravels.Api.Models;

public class UpdateAddressRequest
{
    [Required]
    [MaxLength(250)]
    public required string StreetAddress { get; set; }

    [Required]
    [MaxLength(100)]
    public required string Suburb { get; set; }

    [Required]
    [StringLength(3, MinimumLength = 2)]
    public required string State { get; set; }

    [Required]
    [StringLength(4, MinimumLength = 4)]
    [RegularExpression(@"^\d{4}$", ErrorMessage = "Postcode must be exactly 4 digits")]
    public required string Postcode { get; set; }

    [Required]
    [MaxLength(100)]
    public required string Country { get; set; }
}
