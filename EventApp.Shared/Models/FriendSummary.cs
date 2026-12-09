namespace EventApp.Shared.Models;

/// <summary>A friend plus the upcoming events they're confirmed to attend, for display on the Friends page.</summary>
public class FriendSummary
{
    public User Friend { get; set; } = null!;
    public List<Event> UpcomingEvents { get; set; } = new();
}
