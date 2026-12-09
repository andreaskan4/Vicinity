using EventApp.Shared.Configuration;
using EventApp.Shared.Data;
using EventApp.Shared.Services.Ticketmaster;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EventApp.Shared.Services;

/// <summary>
/// Periodically re-syncs events from Ticketmaster (picking up new events, changed details and
/// cancellations) and removes past ones. Shared by the web host and the MAUI app, which each
/// start it their own way.
/// </summary>
public static class EventRefreshLoop
{
    public static async Task RunAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        // The startup sync has just run (or is running) - wait a full interval before the next one.
        while (!cancellationToken.IsCancellationRequested)
        {
            using (var scope = services.CreateScope())
            {
                var hours = scope.ServiceProvider.GetRequiredService<IOptions<TicketmasterOptions>>().Value.RefreshIntervalHours;
                var interval = TimeSpan.FromHours(Math.Max(0.25, hours));
                try
                {
                    await Task.Delay(interval, cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
            }

            await RefreshOnceAsync(services, cancellationToken);
        }
    }

    public static async Task RefreshOnceAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var logger = scope.ServiceProvider.GetService<ILoggerFactory>()?.CreateLogger(typeof(EventRefreshLoop));
        try
        {
            await scope.ServiceProvider.GetRequiredService<TicketmasterEventSyncService>().SyncEventsAsync(cancellationToken: cancellationToken);
            var removed = await EventCleanup.RemovePastEventsAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>(), cancellationToken);
            logger?.LogInformation("Event refresh done; removed {Removed} past events.", removed);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            // Never let one failed refresh kill the loop.
            logger?.LogWarning(ex, "Event refresh failed; will retry next interval.");
        }
    }
}
