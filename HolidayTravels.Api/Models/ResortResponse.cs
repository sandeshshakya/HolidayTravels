namespace HolidayTravels.Api.Models;

public class ResortResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public AddressResponse? Address { get; set; }
    public List<RoomResponse> Rooms { get; set; } = new();
    public List<ResortImageResponse> Images { get; set; } = new();
}
