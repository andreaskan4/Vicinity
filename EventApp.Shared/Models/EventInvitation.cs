using System.ComponentModel.DataAnnotations.Schema;

namespace EventApp.Shared.Models;

public enum InvitationStatus
{
    Pending,
    Accepted,
    Declined
}

public class EventInvitation
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public int FromUserId { get; set; }
    public int ToUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public InvitationStatus Status { get; set; } = InvitationStatus.Pending;

    /// <summary>Populated by the service layer for display; not stored on this table.</summary>
    [NotMapped]
    public Event? Event { get; set; }

    /// <summary>Populated by the service layer for display; not stored on this table.</summary>
    [NotMapped]
    public string? FromUserName { get; set; }
}
