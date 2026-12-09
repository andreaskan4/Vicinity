using System.Globalization;
using System.Net.Http.Json;
using EventApp.Shared.Configuration;
using EventApp.Shared.Data;
using EventApp.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EventApp.Shared.Services.Ticketmaster;

/// <summary>
/// Pulls events from the Ticketmaster Discovery API and upserts them into the local
/// Events table (matched by ExternalId), so Reservations/Favorites keep working against
/// stable local ids instead of depending on Ticketmaster's ids directly.
/// </summary>
public class TicketmasterEventSyncService
{
    private readonly HttpClient _httpClient;
    private readonly AppDbContext _context;
    private readonly TicketmasterOptions _options;
    private readonly ILogger<TicketmasterEventSyncService> _logger;

    // Startup sync and the location-based sync from Home can overlap; two concurrent upserts
    // would both see "not existing" and race to insert the same event.
    private static readonly SemaphoreSlim SyncLock = new(1, 1);

    public TicketmasterEventSyncService(
        HttpClient httpClient,
        AppDbContext context,
        IOptions<TicketmasterOptions> options,
        ILogger<TicketmasterEventSyncService> logger)
    {
        _httpClient = httpClient;
        _context = context;
        _options = options.Value;
        _logger = logger;
    }

    /// <summary>
    /// When <paramref name="latitude"/>/<paramref name="longitude"/> are supplied, searches
    /// within <paramref name="radiusMiles"/> of that point instead of the whole country - used
    /// to sync events near the user's actual location once it's known (see ILocationProvider).
    /// </summary>
    public async Task<int> SyncEventsAsync(string? keyword = null, string countryCode = "US", int size = 50,
        double? latitude = null, double? longitude = null, double radiusMiles = 50, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            _logger.LogWarning("Ticketmaster API key is not configured; skipping event sync.");
            return 0;
        }

        var startDateTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
        var query = $"discovery/v2/events.json?apikey={Uri.EscapeDataString(_options.ApiKey)}" +
                    $"&size={size}" +
                    $"&startDateTime={startDateTime}" +
                    "&sort=date,asc";

        if (latitude is not null && longitude is not null)
        {
            var latLong = $"{latitude.Value.ToString(CultureInfo.InvariantCulture)},{longitude.Value.ToString(CultureInfo.InvariantCulture)}";
            // Ticketmaster's radius param is an integer number of miles; round up so a user's
            // configured radius is never under-covered by the sync that's supposed to fill it.
            var radiusParam = (int)Math.Ceiling(Math.Clamp(radiusMiles, 1, 500));
            query += $"&latlong={Uri.EscapeDataString(latLong)}&radius={radiusParam}&unit=miles";
        }
        else
        {
            query += $"&countryCode={Uri.EscapeDataString(countryCode)}";
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query += $"&keyword={Uri.EscapeDataString(keyword)}";
        }

        TicketmasterSearchResponse? response;
        try
        {
            response = await _httpClient.GetFromJsonAsync<TicketmasterSearchResponse>(query, cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogWarning(ex, "Failed to reach Ticketmaster; keeping existing event data.");
            return 0;
        }

        // Ticketmaster can list the same event id more than once in a single page.
        var incoming = (response?.Embedded?.Events ?? new List<TicketmasterEvent>())
            .Where(e => !string.IsNullOrWhiteSpace(e.Id))
            .GroupBy(e => e.Id)
            .Select(g => g.First())
            .ToList();
        if (incoming.Count == 0)
        {
            return 0;
        }

        await SyncLock.WaitAsync(cancellationToken);
        try
        {
            return await UpsertAsync(incoming, cancellationToken);
        }
        finally
        {
            SyncLock.Release();
        }
    }

    private static string ShowKey(string title, string location, DateTime date) =>
        $"{title.Trim().ToLowerInvariant()}|{location.Trim().ToLowerInvariant()}|{date:yyyy-MM-dd HH:mm}";

    private async Task<int> UpsertAsync(List<TicketmasterEvent> incoming, CancellationToken cancellationToken)
    {
        var externalIds = incoming.Select(e => e.Id).ToList();
        var existingByExternalId = await _context.Events
            .Where(e => e.ExternalId != null && externalIds.Contains(e.ExternalId))
            .ToDictionaryAsync(e => e.ExternalId!, cancellationToken);

        // The same show/venue/time is sometimes published under several Ticketmaster ids
        // (e.g. duplicate listings); keep only one local row per show occurrence.
        var minDate = incoming.Min(e => ParseDate(e.Dates?.Start) ?? DateTime.MaxValue).Date.AddDays(-1);
        var knownShows = new HashSet<string>(
            (await _context.Events.Where(e => e.Date >= minDate).ToListAsync(cancellationToken))
                .Where(e => e.ExternalId == null || !existingByExternalId.ContainsKey(e.ExternalId))
                .Select(e => ShowKey(e.Title, e.Location, e.Date)));
        foreach (var e in existingByExternalId.Values)
        {
            knownShows.Add(ShowKey(e.Title, e.Location, e.Date));
        }

        var upserted = 0;
        foreach (var tmEvent in incoming)
        {
            var date = ParseDate(tmEvent.Dates?.Start);
            if (date is null)
            {
                _logger.LogDebug("Skipping Ticketmaster event {Id} ({Name}) with no usable date.", tmEvent.Id, tmEvent.Name);
                continue;
            }

            var venue = tmEvent.Embedded?.Venues.FirstOrDefault();
            var location = BuildLocation(venue);
            var (venueLatitude, venueLongitude) = ParseCoordinates(venue?.Location);
            var category = tmEvent.Classifications.FirstOrDefault()?.Segment?.Name ?? "General";
            var imageUrl = SelectImageUrl(tmEvent.Images);
            var description = BuildDescription(tmEvent);
            var saleStatus = tmEvent.Dates?.Status?.Code?.Trim().ToLowerInvariant();
            if (saleStatus == "cancelled") saleStatus = "canceled";

            if (existingByExternalId.TryGetValue(tmEvent.Id, out var existing))
            {
                existing.Title = tmEvent.Name;
                // Never replace good data with a blank from a sparser API response.
                if (!string.IsNullOrWhiteSpace(description))
                {
                    existing.Description = description;
                }
                existing.Date = date.Value;
                existing.Location = location;
                existing.Category = category;
                existing.Latitude = venueLatitude;
                existing.Longitude = venueLongitude;
                if (imageUrl != null)
                {
                    existing.ImageUrl = imageUrl;
                }
                existing.TicketUrl = tmEvent.Url;
                existing.SaleStatus = saleStatus;
                // Clears the invented capacity older versions stored for synced events.
                existing.Capacity = null;
            }
            else
            {
                if (!knownShows.Add(ShowKey(tmEvent.Name, location, date.Value)))
                {
                    _logger.LogDebug("Skipping duplicate listing {Id} ({Name}).", tmEvent.Id, tmEvent.Name);
                    continue;
                }

                _context.Events.Add(new Event
                {
                    ExternalId = tmEvent.Id,
                    Title = tmEvent.Name,
                    Description = description,
                    Date = date.Value,
                    Location = location,
                    Category = category,
                    SaleStatus = saleStatus,
                    Latitude = venueLatitude,
                    Longitude = venueLongitude,
                    ImageUrl = imageUrl,
                    TicketUrl = tmEvent.Url
                });
            }

            upserted++;
        }

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Synced {Count} events from Ticketmaster.", upserted);
        return upserted;
    }

    private static DateTime? ParseDate(TicketmasterStartDate? start)
    {
        if (start is null)
        {
            return null;
        }

        // Use the venue's own local date/time. Ticketmaster's "dateTime" is UTC, which showed a
        // 7 PM Pacific game as "3:00 AM" the next day.
        if (!string.IsNullOrWhiteSpace(start.LocalDate))
        {
            var text = start.LocalTime is null ? start.LocalDate : $"{start.LocalDate} {start.LocalTime}";
            if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
            {
                return parsed;
            }
        }

        return start.DateTime;
    }

    /// <summary>
    /// Ticketmaster always includes a raw "_SOURCE" upload alongside its own cropped 16:9/3:2/4:3
    /// derivatives - the source image is often an odd (non-16:9) aspect ratio, so picking it
    /// over a proper 16:9 crop can produce a badly-cropped thumbnail. Prefer a real 16:9 crop,
    /// at a size suited to phone screens (see below).
    /// </summary>
    private static string? SelectImageUrl(List<TicketmasterImage> images)
    {
        if (images.Count == 0)
        {
            return null;
        }

        // Skip Ticketmaster's generic placeholder art - it isn't a picture of this event.
        var real = images.Where(i => !i.Fallback && !string.IsNullOrWhiteSpace(i.Url)).ToList();
        if (real.Count == 0)
        {
            return null;
        }

        var candidates = real.Where(i => i.Ratio == "16_9").ToList();
        if (candidates.Count == 0)
        {
            candidates = real;
        }

        // Smallest image that's still sharp on a phone-width card (~640px). The old "biggest
        // available" choice downloaded 1-2MB hero images for thumbnails, which is slow and
        // memory-hungry on low-end Android. Fall back to the largest if none reach 640.
        const int targetWidth = 640;
        return candidates.Where(i => i.Width >= targetWidth).OrderBy(i => i.Width).Select(i => i.Url).FirstOrDefault()
            ?? candidates.OrderByDescending(i => i.Width).Select(i => i.Url).FirstOrDefault();
    }

    /// <summary>
    /// Discovery API's own "description" field is the fullest text when present, but is often
    /// blank; fall back through the shorter event-level notes, then to the linked attraction's
    /// (performer/tour's) own description, so cards/detail pages rarely end up with nothing.
    /// </summary>
    private static string BuildDescription(TicketmasterEvent tmEvent)
    {
        var attractionDescription = tmEvent.Embedded?.Attractions
            .Select(a => a.Description)
            .FirstOrDefault(d => !string.IsNullOrWhiteSpace(d));

        // Ticketmaster often sends "" rather than omitting the field entirely, so a plain ??
        // chain wouldn't actually fall through blank values to the next candidate.
        return new[] { tmEvent.Description, tmEvent.Info, tmEvent.PleaseNote, tmEvent.AdditionalInfo, attractionDescription }
            .FirstOrDefault(d => !string.IsNullOrWhiteSpace(d)) ?? string.Empty;
    }

    private static string BuildLocation(TicketmasterVenue? venue)
    {
        if (venue is null)
        {
            return string.Empty;
        }

        var parts = new[] { venue.Name, venue.City?.Name, venue.State?.StateCode }
            .Where(p => !string.IsNullOrWhiteSpace(p));
        return string.Join(", ", parts);
    }

    private static (double Latitude, double Longitude) ParseCoordinates(TicketmasterLocation? location)
    {
        if (location is null)
        {
            return (0, 0);
        }

        var latitude = double.TryParse(location.Latitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var lat) ? lat : 0;
        var longitude = double.TryParse(location.Longitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var lng) ? lng : 0;
        return (latitude, longitude);
    }
}
