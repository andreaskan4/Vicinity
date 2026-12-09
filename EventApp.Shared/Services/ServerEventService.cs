using EventApp.Shared.Models;
using EventApp.Shared.Services;
using EventApp.Shared.Services.Ticketmaster;
using EventApp.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace EventApp.Shared.Services;

public class ServerEventService : IEventService
{
    private readonly AppDbContext _context;
    private readonly TicketmasterEventSyncService _syncService;

    public ServerEventService(AppDbContext context, TicketmasterEventSyncService syncService)
    {
        _context = context;
        _syncService = syncService;
    }

    public Task<int> SyncNearbyEventsAsync(double latitude, double longitude, double radiusMiles) =>
        _syncService.SyncEventsAsync(latitude: latitude, longitude: longitude, radiusMiles: radiusMiles);

    public async Task<CreateEventResult> CreateEventAsync(CreateEventRequest request)
    {
        static CreateEventResult Fail(string error) => new() { Success = false, Error = error };

        if (!await _context.Users.AnyAsync(u => u.Id == request.UserId))
            return Fail("You need to be logged in to create an event.");

        var title = request.Title?.Trim() ?? "";
        var location = request.Location?.Trim() ?? "";
        if (title.Length is 0 or > 120) return Fail("Please enter a title (up to 120 characters).");
        if (location.Length == 0) return Fail("Please enter a venue or address.");
        if (request.Date <= DateTime.Now) return Fail("The event date must be in the future.");
        if (request.Capacity is < 1 or > 100000) return Fail("Capacity must be between 1 and 100,000.");
        if (request.Latitude is < -90 or > 90 || request.Longitude is < -180 or > 180 ||
            (request.Latitude == 0 && request.Longitude == 0))
            return Fail("Please set the event's location on the map (use your current location or enter coordinates).");

        var imageUrl = request.ImageUrl?.Trim();
        if (!string.IsNullOrEmpty(imageUrl) &&
            !(Uri.TryCreate(imageUrl, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https"))
            return Fail("The image link must be a valid http(s) URL.");

        var ev = new Event
        {
            Title = title,
            Description = request.Description?.Trim() ?? "",
            Date = request.Date,
            Location = location,
            Category = string.IsNullOrWhiteSpace(request.Category) ? "Miscellaneous" : request.Category.Trim(),
            Capacity = request.Capacity,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            ImageUrl = string.IsNullOrEmpty(imageUrl) ? null : imageUrl,
            CreatedByUserId = request.UserId
        };
        _context.Events.Add(ev);
        await _context.SaveChangesAsync();
        ev.AvailableTickets = ev.Capacity;
        return new CreateEventResult { Success = true, Event = ev };
    }

    public async Task<IEnumerable<Event>> GetEventsAsync()
    {
        // Ticketmaster sync already only fetches events from today forward (startDateTime),
        // but this also covers any rows synced before that filter existed, or that have since
        // slipped into the past between syncs.
        var events = await _context.Events
            .AsNoTracking()
            .Where(e => e.Date >= DateTime.Today)
            .OrderBy(e => e.Date)
            .ToListAsync();
        await PopulateAvailabilityAsync(events);
        return events;
    }

    public async Task<Event?> GetEventAsync(int id)
    {
        var ev = await _context.Events.FindAsync(id);
        if (ev != null)
        {
            await PopulateAvailabilityAsync(new[] { ev });
        }
        return ev;
    }

    public async Task<List<Event>> GetOccurrencesAsync(int id)
    {
        var ev = await _context.Events.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        if (ev == null) return new List<Event>();

        // Only this show's rows, not the whole catalogue - the details page used to download and
        // re-group every event just to find its sibling dates.
        var today = DateTime.Today;
        var list = await _context.Events.AsNoTracking()
            .Where(e => e.Title == ev.Title && e.Location == ev.Location && (e.Date >= today || e.Id == id))
            .OrderBy(e => e.Date)
            .ToListAsync();
        await PopulateAvailabilityAsync(list);
        return list;
    }

    private async Task PopulateAvailabilityAsync(IReadOnlyCollection<Event> events)
    {
        var eventIds = events.Select(e => e.Id).ToList();
        var reservedCounts = await _context.Reservations
            .Where(r => eventIds.Contains(r.EventId) && r.Status == ReservationStatus.Confirmed)
            .GroupBy(r => r.EventId)
            .Select(g => new { EventId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.EventId, x => x.Count);

        foreach (var ev in events)
        {
            reservedCounts.TryGetValue(ev.Id, out var reserved);
            ev.AvailableTickets = ev.Capacity is { } cap ? Math.Max(0, cap - reserved) : null;
        }
    }
}
