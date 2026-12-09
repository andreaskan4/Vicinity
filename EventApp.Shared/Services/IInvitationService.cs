using EventApp.Shared.Models;

namespace EventApp.Shared.Services;

public interface IInvitationService
{
    Task<IEnumerable<EventInvitation>> GetMyInvitationsAsync(int userId);
    Task<InvitationResult> InviteFriendAsync(int fromUserId, int toUserId, int eventId);
    Task<bool> RespondAsync(int invitationId, int userId, bool accept);
}
