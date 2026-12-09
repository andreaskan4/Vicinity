using System.ComponentModel.DataAnnotations.Schema;

namespace EventApp.Shared.Models;

public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Category { get; set; } = "General";
    /// <summary>
    /// Max in-app reservations; null = no app-side limit. Ticketmaster doesn't expose real
    /// ticket inventory, so synced events leave this null rather than showing an invented number.
    /// </summary>
    public int? Capacity { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    /// <summary>Ticketmaster event id; null for events not sourced from Ticketmaster. Used to upsert on re-sync.</summary>
    public string? ExternalId { get; set; }
    public string? ImageUrl { get; set; }
    public string? TicketUrl { get; set; }

    /// <summary>Organizer's user id for events created in the app; null for Ticketmaster events.</summary>
    public int? CreatedByUserId { get; set; }

    /// <summary>True for events pulled from Ticketmaster - tickets for those are bought on Ticketmaster, not in this app.</summary>
    [NotMapped]
    public bool IsExternal => ExternalId != null;

    /// <summary>Ticketmaster's sale status: onsale, offsale, canceled, postponed or rescheduled. Null if unknown.</summary>
    public string? SaleStatus { get; set; }

    /// <summary>Populated by the service layer (Capacity minus confirmed reservations); null when there is no capacity limit. Not stored.</summary>
    [NotMapped]
    public int? AvailableTickets { get; set; }

    [NotMapped]
    public bool IsSoldOut => AvailableTickets is <= 0;

    /// <summary>False when the event is cancelled/postponed/off sale or the capacity limit is reached.</summary>
    [NotMapped]
    public bool IsBookable => !IsExternal && !IsSoldOut && (SaleStatus is null or "onsale" or "rescheduled");
}
