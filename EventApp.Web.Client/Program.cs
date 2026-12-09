using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using EventApp.Shared.Services;
using EventApp.Shared.Services.Localization;
using EventApp.Web.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Add device-specific services used by the EventApp.Shared project
builder.Services.AddSingleton<IFormFactor, FormFactor>();
builder.Services.AddScoped<ILocationProvider, LocationProvider>();

// Add services for API and Auth
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<IUserService, ClientUserService>();
builder.Services.AddScoped<IEventService, ClientEventService>();
builder.Services.AddScoped<IReservationService, ClientReservationService>();
builder.Services.AddScoped<IFriendService, ClientFriendService>();
builder.Services.AddScoped<IFavoriteService, ClientFavoriteService>();
builder.Services.AddScoped<IInvitationService, ClientInvitationService>();
builder.Services.AddScoped<AuthState>();
builder.Services.AddScoped<SearchState>();
builder.Services.AddScoped<Localizer>();

await builder.Build().RunAsync();