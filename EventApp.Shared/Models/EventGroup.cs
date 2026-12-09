namespace EventApp.Shared.Models;

/// <summary>
/// A UI-side grouping of Event rows that are really the same show/listing on different
/// dates (e.g. a multi-day festival or residency, where Ticketmaster gives each night its
/// own event id). Not persisted - computed on the fly from whatever's already loaded, so
/// reservations/favorites keep working against the individual occurrence's own Event.Id.
/// </summary>
public class EventGroup
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    /// <summary>Every date this show occurs on, soonest first.</summary>
    public List<Event> Occurrences { get; set; } = new();
}
