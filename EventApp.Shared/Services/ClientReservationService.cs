using System.Net.Http.Json;
using EventApp.Shared.Models;

namespace EventApp.Shared.Services;

public class ClientReservationService : IReservationService
{
    private readonly HttpClient _httpClient;

    public ClientReservationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<Reservation>> GetMyReservationsAsync(int userId)
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<Reservation>>($"api/reservations/{userId}")
               ?? Array.Empty<Reservation>();
    }

    public async Task<ReservationResult> ReserveAsync(int userId, int eventId)
    {
        var response = await _httpClient.PostAsJsonAsync("api/reservations", new { userId, eventId });
        return await response.Content.ReadFromJsonAsync<ReservationResult>()
               ?? new ReservationResult { Success = false, Error = "Unexpected error." };
    }

    public async Task<bool> CancelAsync(int reservationId, int userId)
    {
        var response = await _httpClient.PostAsync($"api/reservations/{reservationId}/cancel?userId={userId}", null);
        return response.IsSuccessStatusCode;
    }

    public async Task<ReservationResult> GiftTicketAsync(int fromUserId, int toUserId, int eventId)
    {
        var response = await _httpClient.PostAsJsonAsync("api/reservations/gift", new { fromUserId, toUserId, eventId });
        return await response.Content.ReadFromJsonAsync<ReservationResult>()
               ?? new ReservationResult { Success = false, Error = "Unexpected error." };
    }
}
