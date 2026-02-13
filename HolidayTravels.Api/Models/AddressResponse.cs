namespace HolidayTravels.Api.Models;

public class AddressResponse
{
    public Guid Id { get; set; }
    public string StreetAddress { get; set; } = string.Empty;
    public string Suburb { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Postcode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
}
