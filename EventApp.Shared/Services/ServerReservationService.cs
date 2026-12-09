using EventApp.Shared.Models;
using EventApp.Shared.Services;
using EventApp.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace EventApp.Shared.Services;

public class ServerReservationService : IReservationService
{
    private readonly AppDbContext _context;

    public ServerReservationService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Reservation>> GetMyReservationsAsync(int userId)
    {
        var reservations = await _context.Reservations
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.ReservedAt)
            .ToListAsync();

        await PopulateDisplayFieldsAsync(reservations);

        return reservations;
    }

    public Task<ReservationResult> ReserveAsync(int userId, int eventId)
    {
        return CreateReservationAsync(userId, eventId, giftedByUserId: null);
    }

    public async Task<ReservationResult> GiftTicketAsync(int fromUserId, int toUserId, int eventId)
    {
        if (fromUserId == toUserId)
        {
            return new ReservationResult { Success = false, Error = "You can't gift a ticket to yourself." };
        }

        var areFriends = await _context.Friendships.AnyAsync(f => f.UserId == fromUserId && f.FriendUserId == toUserId);
        if (!areFriends)
        {
            return new ReservationResult { Success = false, Error = "You can only gift tickets to your friends." };
        }

        return await CreateReservationAsync(toUserId, eventId, giftedByUserId: fromUserId);
    }

    private async Task<ReservationResult> CreateReservationAsync(int userId, int eventId, int? giftedByUserId)
    {
        var ev = await _context.Events.FindAsync(eventId);
        if (ev == null)
        {
            return new ReservationResult { Success = false, Error = "Event not found." };
        }

        var alreadyReserved = await _context.Reservations.AnyAsync(r =>
            r.UserId == userId && r.EventId == eventId && r.Status == ReservationStatus.Confirmed);
        if (alreadyReserved)
        {
            var message = giftedByUserId != null
                ? "This person already has a reservation for this event."
                : "You already have a reservation for this event.";
            return new ReservationResult { Success = false, Error = message };
        }

        if (ev.IsExternal)
        {
            return new ReservationResult { Success = false, Error = "Tickets for this event are sold on Ticketmaster." };
        }

        switch (ev.SaleStatus)
        {
            case "canceled":
                return new ReservationResult { Success = false, Error = "This event has been cancelled." };
            case "postponed":
                return new ReservationResult { Success = false, Error = "This event has been postponed." };
            case "offsale":
                return new ReservationResult { Success = false, Error = "Tickets for this event are not currently on sale." };
        }

        if (ev.Capacity is { } capacity)
        {
            var confirmedCount = await _context.Reservations.CountAsync(r =>
                r.EventId == eventId && r.Status == ReservationStatus.Confirmed);
            if (confirmedCount >= capacity)
            {
                return new ReservationResult { Success = false, Error = "Sorry, this event is sold out." };
            }
        }

        var reservation = new Reservation
        {
            UserId = userId,
            EventId = eventId,
            ReservedAt = DateTime.UtcNow,
            Status = ReservationStatus.Confirmed,
            GiftedByUserId = giftedByUserId
        };

        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync();

        reservation.Event = ev;
        return new ReservationResult { Success = true, Reservation = reservation };
    }

    public async Task<bool> CancelAsync(int reservationId, int userId)
    {
        var reservation = await _context.Reservations.FirstOrDefaultAsync(r =>
            r.Id == reservationId && r.UserId == userId);
        if (reservation == null || reservation.Status == ReservationStatus.Cancelled)
        {
            return false;
        }

        reservation.Status = ReservationStatus.Cancelled;
        await _context.SaveChangesAsync();
        return true;
    }

    private async Task PopulateDisplayFieldsAsync(List<Reservation> reservations)
    {
        var eventIds = reservations.Select(r => r.EventId).Distinct().ToList();
        var events = await _context.Events
            .Where(e => eventIds.Contains(e.Id))
            .ToDictionaryAsync(e => e.Id);

        var gifterIds = reservations.Where(r => r.GiftedByUserId.HasValue).Select(r => r.GiftedByUserId!.Value).Distinct().ToList();
        var gifters = gifterIds.Count > 0
            ? await _context.Users.Where(u => gifterIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id)
            : new Dictionary<int, User>();

        foreach (var reservation in reservations)
        {
            events.TryGetValue(reservation.EventId, out var ev);
            reservation.Event = ev;

            if (reservation.GiftedByUserId.HasValue && gifters.TryGetValue(reservation.GiftedByUserId.Value, out var gifter))
            {
                reservation.GiftedByName = gifter.Name;
            }
        }
    }
}
