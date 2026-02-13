using System.ComponentModel.DataAnnotations;

namespace HolidayTravels.Api.Models;

public class CreateRoomRequest
{
    [Required]
    [MaxLength(100)]
    public required string Name { get; set; }

    [Required]
    [Range(1, 20)]
    public required int Capacity { get; set; }

    [Required]
    [Range(0.01, 10000.00)]
    public required decimal PricePerNight { get; set; }
}
