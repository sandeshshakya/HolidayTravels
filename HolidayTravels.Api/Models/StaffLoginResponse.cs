namespace HolidayTravels.Api.Models;

public class StaffLoginResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Token { get; set; }
    public StaffProfileResponse? Profile { get; set; }
}
