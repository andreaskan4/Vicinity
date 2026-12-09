using System.Net.Http.Json;
using EventApp.Shared.Models;

namespace EventApp.Shared.Services;

public class ClientFriendService : IFriendService
{
    private readonly HttpClient _httpClient;

    public ClientFriendService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<FriendSummary>> GetFriendsAsync(int userId)
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<FriendSummary>>($"api/friends/{userId}")
               ?? Array.Empty<FriendSummary>();
    }

    public async Task<FriendActionResult> AddFriendAsync(int userId, string emailOrCode)
    {
        var response = await _httpClient.PostAsJsonAsync("api/friends", new { userId, emailOrCode });
        return await response.Content.ReadFromJsonAsync<FriendActionResult>()
               ?? new FriendActionResult { Success = false, Error = "Unexpected error." };
    }
}
