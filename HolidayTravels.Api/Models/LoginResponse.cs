namespace HolidayTravels.Api.Models;

public class LoginResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Token { get; set; }
    public MemberProfileResponse? Profile { get; set; }
}
