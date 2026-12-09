using EventApp.Shared.Models;

namespace EventApp.Shared.Services;

public interface IReservationService
{
    Task<IEnumerable<Reservation>> GetMyReservationsAsync(int userId);
    Task<ReservationResult> ReserveAsync(int userId, int eventId);
    Task<bool> CancelAsync(int reservationId, int userId);
    Task<ReservationResult> GiftTicketAsync(int fromUserId, int toUserId, int eventId);
}
