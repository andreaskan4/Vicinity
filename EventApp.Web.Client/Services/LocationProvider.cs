using EventApp.Shared.Services;
using Microsoft.JSInterop;

namespace EventApp.Web.Client.Services;

public class LocationProvider : ILocationProvider
{
    private readonly IJSRuntime _jsRuntime;

    public LocationProvider(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task<(double Latitude, double Longitude)?> GetCurrentLocationAsync()
    {
        try
        {
            var position = await _jsRuntime.InvokeAsync<GeoPosition?>("vicinity.getCurrentPosition");
            return position is null ? null : (position.Latitude, position.Longitude);
        }
        catch (JSException)
        {
            return null;
        }
    }

    private class GeoPosition
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}
