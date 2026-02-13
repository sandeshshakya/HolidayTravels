namespace HolidayTravels.Api.Models;

public class RoomResponse
{
    public Guid Id { get; set; }
    public Guid ResortId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public decimal PricePerNight { get; set; }
}
