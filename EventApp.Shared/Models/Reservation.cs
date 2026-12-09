using System.ComponentModel.DataAnnotations.Schema;

namespace EventApp.Shared.Models;

public enum ReservationStatus
{
    Confirmed,
    Cancelled
}

public class Reservation
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public int UserId { get; set; }
    public DateTime ReservedAt { get; set; } = DateTime.UtcNow;
    public ReservationStatus Status { get; set; } = ReservationStatus.Confirmed;

    /// <summary>Set when another user gifted this ticket instead of the holder booking it themself.</summary>
    public int? GiftedByUserId { get; set; }

    /// <summary>Populated by the service layer for display; not stored on this table.</summary>
    [NotMapped]
    public Event? Event { get; set; }

    /// <summary>Populated by the service layer for display; not stored on this table.</summary>
    [NotMapped]
    public string? GiftedByName { get; set; }
}
