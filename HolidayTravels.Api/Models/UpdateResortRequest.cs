using System.ComponentModel.DataAnnotations;

namespace HolidayTravels.Api.Models;

public class UpdateResortRequest
{
    [Required]
    [MaxLength(200)]
    public required string Name { get; set; }

    [Required]
    public required string Description { get; set; }

    public UpdateAddressRequest? Address { get; set; }
}
