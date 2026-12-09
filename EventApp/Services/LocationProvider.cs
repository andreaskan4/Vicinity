using EventApp.Shared.Services;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;

namespace EventApp.Services;

public class LocationProvider : ILocationProvider
{
    public async Task<(double Latitude, double Longitude)?> GetCurrentLocationAsync()
    {
        try
        {
            // Permissions.RequestAsync needs the current Activity/UI context on Android and is
            // only documented to be safe from the main thread - BlazorWebView component
            // lifecycle callbacks aren't guaranteed to already be on it.
            return await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                if (status != PermissionStatus.Granted)
                {
                    return ((double Latitude, double Longitude)?)null;
                }

                var location = await Geolocation.Default.GetLastKnownLocationAsync()
                    ?? await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10)));

                return location is null ? null : (location.Latitude, location.Longitude);
            });
        }
        catch (Exception)
        {
            // Permission denied, location services disabled, or timed out - caller falls back
            // to the default (non-location-scoped) event list.
            return null;
        }
    }
}
