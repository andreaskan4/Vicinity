using EventApp.Shared.Models;

namespace EventApp.Shared.Services;

public static class EventGrouping
{
    /// <summary>Groups events that share a title and venue (different dates of the same show) into one EventGroup each.</summary>
    public static List<EventGroup> Group(IEnumerable<Event> events)
    {
        return events
            .GroupBy(e => (Title: e.Title.Trim().ToLowerInvariant(), Location: e.Location.Trim().ToLowerInvariant()))
            .Select(g =>
            {
                // Collapse rows for the same show at the same date/time (duplicate listings),
                // keeping the oldest row so existing reservations/favorites stay valid.
                var occurrences = g.OrderBy(e => e.Id)
                    .GroupBy(e => e.Date)
                    .Select(d => d.First())
                    .OrderBy(e => e.Date)
                    .ToList();
                var first = occurrences[0];
                return new EventGroup
                {
                    Title = first.Title,
                    // Different dates of the same show sometimes have slightly different
                    // per-date blurbs (or none at all) - the longest one is usually the most
                    // complete description of the show itself.
                    Description = occurrences.Select(e => e.Description).OrderByDescending(d => d.Length).First(),
                    Location = first.Location,
                    Category = first.Category,
                    ImageUrl = occurrences.Select(e => e.ImageUrl).FirstOrDefault(u => !string.IsNullOrWhiteSpace(u)),
                    Latitude = first.Latitude,
                    Longitude = first.Longitude,
                    Occurrences = occurrences
                };
            })
            .ToList();
    }
}
