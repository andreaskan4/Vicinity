using EventApp.Shared.Models;

namespace EventApp.Shared.Services;

public interface IFriendService
{
    Task<IEnumerable<FriendSummary>> GetFriendsAsync(int userId);
    Task<FriendActionResult> AddFriendAsync(int userId, string emailOrCode);
}
