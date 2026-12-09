using System.ComponentModel.DataAnnotations.Schema;

namespace EventApp.Shared.Models;

/// <summary>
/// Stored as a symmetric pair - adding a friend creates one row (UserId, FriendUserId) and one
/// reverse row (FriendUserId, UserId) - so "get my friends" is always a simple one-sided query.
/// </summary>
public class Friendship
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int FriendUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Populated by the service layer for display; not stored on this table.</summary>
    [NotMapped]
    public User? Friend { get; set; }
}
