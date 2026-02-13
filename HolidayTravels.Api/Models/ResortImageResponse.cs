namespace HolidayTravels.Api.Models;

public class ResortImageResponse
{
    public Guid Id { get; set; }
    public Guid ResortId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public int FileSize { get; set; }
    public string StoragePath { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
    public int SortOrder { get; set; }
    public DateTime CreatedOn { get; set; }
}
