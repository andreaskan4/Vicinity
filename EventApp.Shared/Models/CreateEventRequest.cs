namespace EventApp.Shared.Models;

public class CreateEventRequest
{
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Category { get; set; } = "Miscellaneous";
    public int Capacity { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string? ImageUrl { get; set; }
}

public class CreateEventResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }
    public Event? Event { get; set; }
}
