using System.Net.Http.Json;

namespace EventApp.Shared.Services;

public class ClientFavoriteService : IFavoriteService
{
    private readonly HttpClient _httpClient;

    public ClientFavoriteService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<int>> GetMyFavoriteEventIdsAsync(int userId)
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<int>>($"api/favorites/{userId}")
               ?? Array.Empty<int>();
    }

    public async Task<bool> ToggleFavoriteAsync(int userId, int eventId)
    {
        var response = await _httpClient.PostAsJsonAsync("api/favorites/toggle", new { userId, eventId });
        if (!response.IsSuccessStatusCode) return false;
        return await response.Content.ReadFromJsonAsync<bool>();
    }
}
