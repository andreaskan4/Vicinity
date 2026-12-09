using EventApp.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace EventApp.Shared.Services;

public static class EventCleanup
{
    /// <summary>
    /// Deletes events that ended before yesterday (a day's grace covers time zones), along with
    /// their favorites and invitations. Events anyone has a reservation for are kept so ticket
    /// history stays intact. Returns the number of events removed.
    /// </summary>
    public static async Task<int> RemovePastEventsAsync(AppDbContext context, CancellationToken cancellationToken = default)
    {
        var cutoff = DateTime.Today.AddDays(-1);

        var staleIds = await context.Events
            .Where(e => e.Date < cutoff && !context.Reservations.Any(r => r.EventId == e.Id))
            .Select(e => e.Id)
            .ToListAsync(cancellationToken);
        if (staleIds.Count == 0)
        {
            return 0;
        }

        await context.Favorites.Where(f => staleIds.Contains(f.EventId)).ExecuteDeleteAsync(cancellationToken);
        await context.Invitations.Where(i => staleIds.Contains(i.EventId)).ExecuteDeleteAsync(cancellationToken);
        return await context.Events.Where(e => staleIds.Contains(e.Id)).ExecuteDeleteAsync(cancellationToken);
    }
}
