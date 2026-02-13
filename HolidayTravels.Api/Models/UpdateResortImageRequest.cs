using System.ComponentModel.DataAnnotations;

namespace HolidayTravels.Api.Models;

public class UpdateResortImageRequest
{
    public bool? IsPrimary { get; set; }

    [Range(0, 1000)]
    public int? SortOrder { get; set; }
}
