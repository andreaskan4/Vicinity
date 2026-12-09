using System.Net.Http.Json;
using EventApp.Shared.Models;
using EventApp.Shared.Services;

namespace EventApp.Shared.Services;

public class ClientEventService : IEventService
{
    private readonly HttpClient _httpClient;

    public ClientEventService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<Event>> GetEventsAsync()
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<Event>>("api/events") ?? Array.Empty<Event>();
    }

    public async Task<Event?> GetEventAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Event>($"api/events/{id}");
    }

    public async Task<List<Event>> GetOccurrencesAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<List<Event>>($"api/events/{id}/occurrences") ?? new List<Event>();
    }

    public async Task<CreateEventResult> CreateEventAsync(CreateEventRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/events/create", request);
        return await response.Content.ReadFromJsonAsync<CreateEventResult>()
            ?? new CreateEventResult { Success = false, Error = "Unexpected response from the server." };
    }

    public async Task<int> SyncNearbyEventsAsync(double latitude, double longitude, double radiusMiles)
    {
        var lat = latitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var lon = longitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var radius = radiusMiles.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var response = await _httpClient.PostAsync($"api/events/sync?lat={lat}&lon={lon}&radiusMiles={radius}", null);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<SyncResult>();
        return result?.Synced ?? 0;
    }

    private class SyncResult
    {
        public int Synced { get; set; }
    }
}
