using System.Net.Http.Json;
using EventApp.Shared.Models;

namespace EventApp.Shared.Services;

public class ClientInvitationService : IInvitationService
{
    private readonly HttpClient _httpClient;

    public ClientInvitationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<EventInvitation>> GetMyInvitationsAsync(int userId)
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<EventInvitation>>($"api/invitations/{userId}")
               ?? Array.Empty<EventInvitation>();
    }

    public async Task<InvitationResult> InviteFriendAsync(int fromUserId, int toUserId, int eventId)
    {
        var response = await _httpClient.PostAsJsonAsync("api/invitations", new { fromUserId, toUserId, eventId });
        return await response.Content.ReadFromJsonAsync<InvitationResult>()
               ?? new InvitationResult { Success = false, Error = "Unexpected error." };
    }

    public async Task<bool> RespondAsync(int invitationId, int userId, bool accept)
    {
        var response = await _httpClient.PostAsync($"api/invitations/{invitationId}/respond?userId={userId}&accept={accept}", null);
        return response.IsSuccessStatusCode;
    }
}
