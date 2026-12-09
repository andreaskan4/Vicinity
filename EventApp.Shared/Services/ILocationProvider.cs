namespace EventApp.Shared.Services;

public interface ILocationProvider
{
    /// <summary>Returns the user's current coordinates, or null if unavailable/denied.</summary>
    Task<(double Latitude, double Longitude)?> GetCurrentLocationAsync();
}
