using EventApp.Shared.Services;

namespace EventApp.Web.Services;

/// <summary>
/// Stub used only during server-side prerendering, where there's no browser to ask - the
/// real implementation (EventApp.Web.Client's) runs once the WASM circuit is interactive.
/// </summary>
public class LocationProvider : ILocationProvider
{
    public Task<(double Latitude, double Longitude)?> GetCurrentLocationAsync() =>
        Task.FromResult<(double, double)?>(null);
}
