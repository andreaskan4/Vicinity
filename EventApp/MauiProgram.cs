using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using EventApp.Shared.Services;
using EventApp.Shared.Services.Localization;
using EventApp.Shared.Services.Ticketmaster;
using EventApp.Shared.Configuration;
using EventApp.Shared.Data;
using EventApp.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Maui.Storage;

namespace EventApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts => { fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular"); });

        // Bundles the Ticketmaster key into the compiled app package via a git-ignored local
        // asset (EventApp/Resources/Raw/appsettings.Local.json - see .gitignore, never
        // committed). This is what actually works on Android/iOS, since those sandboxes can't
        // reach the desktop User Secrets store. It does mean the key ships inside the built
        // app; acceptable for now (a rate-limited, non-payment API key) until event fetching
        // moves server-side instead of on-device.
        try
        {
            using var stream = FileSystem.OpenAppPackageFileAsync("appsettings.Local.json").GetAwaiter().GetResult();
            builder.Configuration.AddJsonStream(stream);
        }
        catch (Exception)
        {
            // Asset not bundled (e.g. you haven't created it yet) - continue without it.
        }

        // Also read EventApp.Web's User Secrets store (same UserSecretsId), so a value set via
        // `dotnet user-secrets` takes precedence when it's reachable. Only resolves on desktop
        // targets (Windows/MacCatalyst); on Android/iOS this is a harmless no-op.
        try
        {
            builder.Configuration.AddUserSecrets("75f8d283-a314-4cb9-9b8c-5a1cb9442bed");
        }
        catch (Exception)
        {
            // Not supported on this platform - continue without it.
        }

        // Add device-specific services used by the EventApp.Shared project
        builder.Services.AddSingleton<IFormFactor, FormFactor>();
        builder.Services.AddScoped<ILocationProvider, LocationProvider>();

        builder.Services.Configure<TicketmasterOptions>(builder.Configuration.GetSection(TicketmasterOptions.SectionName));
        builder.Services.AddHttpClient<TicketmasterEventSyncService>(client =>
        {
            client.BaseAddress = new Uri("https://app.ticketmaster.com/");
        });

        // The app talks to its own on-device database instead of the dev machine's API, so it
        // works standalone (e.g. to demo on a phone with no connection back to a PC).
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "vicinity.db");
        builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite($"Data Source={dbPath}"));

        builder.Services.AddScoped<IUserService, ServerUserService>();
        builder.Services.AddScoped<IEventService, ServerEventService>();
        builder.Services.AddScoped<IReservationService, ServerReservationService>();
        builder.Services.AddScoped<IFriendService, ServerFriendService>();
        builder.Services.AddScoped<IFavoriteService, ServerFavoriteService>();
        builder.Services.AddScoped<IInvitationService, ServerInvitationService>();
        builder.Services.AddScoped<AuthState>();
        builder.Services.AddScoped<SearchState>();
        builder.Services.AddScoped<Localizer>();

        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();

            // There are no EF migrations yet (see the same note in EventApp.Web/Program.cs), so
            // an on-device db created before a model change (e.g. this session's new ExternalId/
            // ImageUrl/TicketUrl columns) stays stale - EnsureCreated() only creates the schema
            // when the db file doesn't exist at all, it never alters an existing one. Unlike the
            // web project, we don't want to wipe this db on every single launch (the whole point
            // of an on-device db is that reservations/favorites persist between app opens), so
            // instead detect an actual schema mismatch and only then rebuild from scratch.
            // This is local disk I/O only (no network), so it's safe/fast to do synchronously here.
            if (!IsSchemaUpToDate(db))
            {
                db.Database.EnsureDeleted();
                db.Database.EnsureCreated();
            }
        }

        // Populate real events from Ticketmaster in the background instead of blocking app
        // startup on it: this is a network call, and blocking the main/UI thread on it here
        // with GetAwaiter().GetResult() risks a hang (or a sync-over-async deadlock) on real
        // devices with slow/flaky networks - which looks exactly like "the app won't open".
        // Home.razor's own location-based sync (once the page is up) covers getting real data
        // in either case, so this is just a best-effort head start using a fresh scope, since
        // the one above is disposed by the time this runs.
        _ = Task.Run(async () =>
        {
            try
            {
                using var backgroundScope = app.Services.CreateScope();
                await backgroundScope.ServiceProvider.GetRequiredService<TicketmasterEventSyncService>().SyncEventsAsync();
                await EventApp.Shared.Services.EventCleanup.RemovePastEventsAsync(backgroundScope.ServiceProvider.GetRequiredService<AppDbContext>());
                await EventApp.Shared.Data.DemoDataSeeder.SeedAsync(backgroundScope.ServiceProvider.GetRequiredService<AppDbContext>());
            }
            catch (Exception)
            {
                // Best-effort: app still works against whatever's already cached locally.
            }
        });

        // Keep events fresh (and drop past ones) while the app stays open.
        _ = Task.Run(() => EventApp.Shared.Services.EventRefreshLoop.RunAsync(app.Services, CancellationToken.None));

        return app;
    }

    private static bool IsSchemaUpToDate(AppDbContext db)
    {
        try
        {
            db.Events.Select(e => e.ExternalId).FirstOrDefault();
            db.Users.Select(u => u.Language).FirstOrDefault();
            db.Events.Select(e => e.SaleStatus).FirstOrDefault();
            db.Events.Select(e => e.CreatedByUserId).FirstOrDefault();
            return true;
        }
        catch (SqliteException)
        {
            return false;
        }
    }
}