using EventApp.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace EventApp.Shared.Data;

/// <summary>
/// Gives the demo account (test@example.com, Id 1) a couple of favorites/a reservation to
/// show in the map/calendar right away. Runs at startup, after Ticketmaster sync, since real
/// event ids aren't known until then and can't be baked into EF migration seed data.
/// </summary>
public static class DemoDataSeeder
{
    private const int DemoUserId = 1;

    public static async Task SeedAsync(AppDbContext context, CancellationToken cancellationToken = default)
    {
        var alreadySeeded = await context.Favorites.AnyAsync(f => f.UserId == DemoUserId, cancellationToken)
            || await context.Reservations.AnyAsync(r => r.UserId == DemoUserId, cancellationToken);
        if (alreadySeeded)
        {
            return;
        }

        var events = await context.Events
            .OrderBy(e => e.Date)
            .Take(3)
            .ToListAsync(cancellationToken);
        if (events.Count == 0)
        {
            return;
        }

        var now = events[0].Date < DateTime.UtcNow ? events[0].Date : DateTime.UtcNow;

        context.Favorites.Add(new Favorite { UserId = DemoUserId, EventId = events[0].Id, CreatedAt = now });
        if (events.Count > 1)
        {
            context.Favorites.Add(new Favorite { UserId = DemoUserId, EventId = events[1].Id, CreatedAt = now });
        }
        if (events.Count > 2)
        {
            context.Reservations.Add(new Reservation { UserId = DemoUserId, EventId = events[2].Id, Status = ReservationStatus.Confirmed, ReservedAt = now });
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
