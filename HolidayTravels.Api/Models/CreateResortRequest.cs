using System.ComponentModel.DataAnnotations;

namespace HolidayTravels.Api.Models;

public class CreateResortRequest
{
    [Required]
    [MaxLength(200)]
    public required string Name { get; set; }

    [Required]
    public required string Description { get; set; }

    [Required]
    public required CreateAddressRequest Address { get; set; }
}
