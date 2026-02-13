using System.ComponentModel.DataAnnotations;

namespace HolidayTravels.Api.Models;

public class UploadResortImageRequest
{
    [Required]
    public required IFormFile Image { get; set; }

    public bool IsPrimary { get; set; } = false;

    [Range(0, 1000)]
    public int SortOrder { get; set; } = 0;
}
