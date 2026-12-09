using EventApp.Shared.Models;

namespace EventApp.Shared.Services;

public interface IEventService
{
    Task<IEnumerable<Event>> GetEventsAsync();
    Task<Event?> GetEventAsync(int id);

    /// <summary>Every upcoming date of the same show as the given event (same title and venue), including that event.</summary>
    Task<List<Event>> GetOccurrencesAsync(int id);

    /// <summary>Creates an organizer-hosted event with a real capacity that in-app reservations count against.</summary>
    Task<CreateEventResult> CreateEventAsync(CreateEventRequest request);

    /// <summary>Re-syncs from Ticketmaster within radiusMiles of the given coordinates; returns the number of events synced.</summary>
    Task<int> SyncNearbyEventsAsync(double latitude, double longitude, double radiusMiles);
}
