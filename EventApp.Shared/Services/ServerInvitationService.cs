using EventApp.Shared.Models;
using EventApp.Shared.Services;
using EventApp.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace EventApp.Shared.Services;

public class ServerInvitationService : IInvitationService
{
    private readonly AppDbContext _context;

    public ServerInvitationService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<EventInvitation>> GetMyInvitationsAsync(int userId)
    {
        var invitations = await _context.Invitations
            .Where(i => i.ToUserId == userId)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        var eventIds = invitations.Select(i => i.EventId).Distinct().ToList();
        var events = await _context.Events.Where(e => eventIds.Contains(e.Id)).ToDictionaryAsync(e => e.Id);

        var fromIds = invitations.Select(i => i.FromUserId).Distinct().ToList();
        var fromUsers = await _context.Users.Where(u => fromIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id);

        foreach (var invitation in invitations)
        {
            events.TryGetValue(invitation.EventId, out var ev);
            invitation.Event = ev;

            if (fromUsers.TryGetValue(invitation.FromUserId, out var fromUser))
            {
                invitation.FromUserName = fromUser.Name;
            }
        }

        return invitations;
    }

    public async Task<InvitationResult> InviteFriendAsync(int fromUserId, int toUserId, int eventId)
    {
        if (fromUserId == toUserId)
        {
            return new InvitationResult { Success = false, Error = "You can't invite yourself." };
        }

        var areFriends = await _context.Friendships.AnyAsync(f => f.UserId == fromUserId && f.FriendUserId == toUserId);
        if (!areFriends)
        {
            return new InvitationResult { Success = false, Error = "You can only invite your friends." };
        }

        var ev = await _context.Events.FindAsync(eventId);
        if (ev == null)
        {
            return new InvitationResult { Success = false, Error = "Event not found." };
        }

        var alreadyHasTicket = await _context.Reservations.AnyAsync(r =>
            r.UserId == toUserId && r.EventId == eventId && r.Status == ReservationStatus.Confirmed);
        if (alreadyHasTicket)
        {
            return new InvitationResult { Success = false, Error = "This friend already has a ticket for this event." };
        }

        var alreadyInvited = await _context.Invitations.AnyAsync(i =>
            i.FromUserId == fromUserId && i.ToUserId == toUserId && i.EventId == eventId && i.Status == InvitationStatus.Pending);
        if (alreadyInvited)
        {
            return new InvitationResult { Success = false, Error = "You've already invited this friend to this event." };
        }

        var invitation = new EventInvitation
        {
            FromUserId = fromUserId,
            ToUserId = toUserId,
            EventId = eventId,
            Status = InvitationStatus.Pending
        };

        _context.Invitations.Add(invitation);
        await _context.SaveChangesAsync();

        invitation.Event = ev;
        return new InvitationResult { Success = true, Invitation = invitation };
    }

    public async Task<bool> RespondAsync(int invitationId, int userId, bool accept)
    {
        var invitation = await _context.Invitations.FirstOrDefaultAsync(i => i.Id == invitationId && i.ToUserId == userId);
        if (invitation == null || invitation.Status != InvitationStatus.Pending)
        {
            return false;
        }

        invitation.Status = accept ? InvitationStatus.Accepted : InvitationStatus.Declined;
        await _context.SaveChangesAsync();
        return true;
    }
}
