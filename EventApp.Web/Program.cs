using EventApp.Web.Components;
using EventApp.Shared.Services;
using EventApp.Shared.Services.Localization;
using EventApp.Shared.Services.Ticketmaster;
using EventApp.Shared.Configuration;
using EventApp.Shared.Models;
using EventApp.Shared.Data;
using EventApp.Web.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

// Configure SQLite database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=app.db"));

// Register Server-side services (for SSR and API endpoints)
builder.Services.AddScoped<IEventService, ServerEventService>();
builder.Services.AddScoped<IUserService, ServerUserService>();
builder.Services.AddScoped<IReservationService, ServerReservationService>();
builder.Services.AddScoped<IFriendService, ServerFriendService>();
builder.Services.AddScoped<IFavoriteService, ServerFavoriteService>();
builder.Services.AddScoped<IInvitationService, ServerInvitationService>();
builder.Services.AddScoped<AuthState>();
builder.Services.AddScoped<SearchState>();
builder.Services.AddScoped<Localizer>();

// Add device-specific services used by the EventApp.Shared project
builder.Services.AddSingleton<IFormFactor, FormFactor>();
builder.Services.AddScoped<ILocationProvider, LocationProvider>();

// Ticketmaster Discovery API - pulls real events into the local Events table on startup.
// The API key/secret are read from configuration (User Secrets in Development; set real
// values via environment variables or a secret store in other environments) - never hardcoded.
builder.Services.Configure<TicketmasterOptions>(builder.Configuration.GetSection(TicketmasterOptions.SectionName));
builder.Services.AddHttpClient<TicketmasterEventSyncService>(client =>
{
    client.BaseAddress = new Uri("https://app.ticketmaster.com/");
});

builder.Services.AddHostedService<EventApp.Web.Services.EventRefreshHostedService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

// Only rewrite failed-status Blazor page requests to /not-found; API responses (401/404/etc.)
// must pass through untouched, or re-executing them as a Blazor request trips antiforgery
// validation on the original POST/JSON request and masks the real status code.
app.UseWhen(
    context => !context.Request.Path.StartsWithSegments("/api"),
    branch => branch.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true));

// Skip the HTTPS redirect for API calls: the MAUI client deliberately talks plain HTTP to
// 10.0.2.2/localhost for local dev (see network_security_config.xml), and a redirect to
// https would hit the untrusted ASP.NET Core dev certificate on-device and fail the request.
app.UseWhen(
    context => !context.Request.Path.StartsWithSegments("/api"),
    branch => branch.UseHttpsRedirection());

app.UseAntiforgery();

app.MapStaticAssets();

// Minimal APIs for Client apps (MAUI & WebAssembly)
app.MapGet("/api/events", async (IEventService eventService) => 
    await eventService.GetEventsAsync());

app.MapGet("/api/events/{id:int}", async (int id, IEventService eventService) =>
    await eventService.GetEventAsync(id) is Event ev ? Results.Ok(ev) : Results.NotFound());

app.MapGet("/api/events/{id:int}/occurrences", async (int id, IEventService eventService) =>
    Results.Ok(await eventService.GetOccurrencesAsync(id)));

app.MapPost("/api/events/create", async (CreateEventRequest request, IEventService eventService) =>
    Results.Ok(await eventService.CreateEventAsync(request)));

app.MapPost("/api/events/sync", async (double? lat, double? lon, double? radiusMiles, TicketmasterEventSyncService syncService) =>
    Results.Ok(new { synced = await syncService.SyncEventsAsync(latitude: lat, longitude: lon, radiusMiles: radiusMiles ?? 50) }));

app.MapPost("/api/users/login", async (User loginAttempt, IUserService userService) =>
{
    var user = await userService.LoginAsync(loginAttempt.Email, loginAttempt.PasswordHash);
    return user is not null ? Results.Ok(user) : Results.Unauthorized();
});

app.MapPost("/api/users/register", async (RegisterRequest request, IUserService userService) =>
{
    var result = await userService.RegisterAsync(request.Name, request.Email, request.Password);
    return Results.Ok(result);
});

app.MapGet("/api/users/{id:int}", async (int id, IUserService userService) =>
    await userService.GetUserAsync(id) is User user ? Results.Ok(user) : Results.NotFound());

app.MapPut("/api/users", async (User user, IUserService userService) =>
    await userService.UpdateUserAsync(user) ? Results.Ok() : Results.NotFound());

app.MapGet("/api/reservations/{userId:int}", async (int userId, IReservationService reservationService) =>
    Results.Ok(await reservationService.GetMyReservationsAsync(userId)));

app.MapPost("/api/reservations", async (ReserveRequest request, IReservationService reservationService) =>
    Results.Ok(await reservationService.ReserveAsync(request.UserId, request.EventId)));

app.MapPost("/api/reservations/{id:int}/cancel", async (int id, int userId, IReservationService reservationService) =>
    await reservationService.CancelAsync(id, userId) ? Results.Ok() : Results.NotFound());

app.MapPost("/api/reservations/gift", async (GiftRequest request, IReservationService reservationService) =>
    Results.Ok(await reservationService.GiftTicketAsync(request.FromUserId, request.ToUserId, request.EventId)));

app.MapGet("/api/friends/{userId:int}", async (int userId, IFriendService friendService) =>
    Results.Ok(await friendService.GetFriendsAsync(userId)));

app.MapPost("/api/friends", async (AddFriendRequest request, IFriendService friendService) =>
    Results.Ok(await friendService.AddFriendAsync(request.UserId, request.EmailOrCode)));

app.MapGet("/api/favorites/{userId:int}", async (int userId, IFavoriteService favoriteService) =>
    Results.Ok(await favoriteService.GetMyFavoriteEventIdsAsync(userId)));

app.MapPost("/api/favorites/toggle", async (ToggleFavoriteRequest request, IFavoriteService favoriteService) =>
    Results.Ok(await favoriteService.ToggleFavoriteAsync(request.UserId, request.EventId)));

app.MapGet("/api/invitations/{userId:int}", async (int userId, IInvitationService invitationService) =>
    Results.Ok(await invitationService.GetMyInvitationsAsync(userId)));

app.MapPost("/api/invitations", async (InviteRequest request, IInvitationService invitationService) =>
    Results.Ok(await invitationService.InviteFriendAsync(request.FromUserId, request.ToUserId, request.EventId)));

app.MapPost("/api/invitations/{id:int}/respond", async (int id, int userId, bool accept, IInvitationService invitationService) =>
    await invitationService.RespondAsync(id, userId, accept) ? Results.Ok() : Results.NotFound());

app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(
        typeof(EventApp.Shared._Imports).Assembly,
        typeof(EventApp.Web.Client._Imports).Assembly);

// Automatically apply migrations and seed data on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (app.Environment.IsDevelopment())
    {
        // There are no EF migrations yet and the schema is still evolving. EnsureCreated()
        // silently no-ops against an existing database file, so a db created before a model
        // change (e.g. missing a new column/table) stays stale and every query against it
        // fails at runtime. Reset on every dev run so the schema always matches the current
        // model. NOTE: this wipes the *entire* database every time this app restarts in
        // Development, not just the seed rows - any account you register or ticket you
        // reserve while testing locally will be gone on the next restart.
        db.Database.EnsureDeleted();
    }

    db.Database.EnsureCreated(); // Uses EnsureCreated instead of Migrate for simplicity in SQLite without having to run EF tools

    // Populate real events from Ticketmaster; a failed/offline sync just leaves whatever
    // events already exist locally rather than blocking app startup.
    await scope.ServiceProvider.GetRequiredService<TicketmasterEventSyncService>().SyncEventsAsync();
    await EventCleanup.RemovePastEventsAsync(db);
    await DemoDataSeeder.SeedAsync(db);
}

app.Run();

record RegisterRequest(string Name, string Email, string Password);
record ReserveRequest(int UserId, int EventId);
record GiftRequest(int FromUserId, int ToUserId, int EventId);
record AddFriendRequest(int UserId, string EmailOrCode);
record ToggleFavoriteRequest(int UserId, int EventId);
record InviteRequest(int FromUserId, int ToUserId, int EventId);