using EventApp.Shared.Models;
using EventApp.Shared.Services;
using EventApp.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace EventApp.Shared.Services;

public class ServerFriendService : IFriendService
{
    private readonly AppDbContext _context;

    public ServerFriendService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<FriendSummary>> GetFriendsAsync(int userId)
    {
        var friendIds = await _context.Friendships
            .Where(f => f.UserId == userId)
            .Select(f => f.FriendUserId)
            .ToListAsync();

        if (friendIds.Count == 0)
        {
            return Array.Empty<FriendSummary>();
        }

        var friends = await _context.Users.Where(u => friendIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id);

        var now = DateTime.UtcNow;
        var upcomingReservations = await _context.Reservations
            .Where(r => friendIds.Contains(r.UserId) && r.Status == ReservationStatus.Confirmed)
            .ToListAsync();

        var eventIds = upcomingReservations.Select(r => r.EventId).Distinct().ToList();
        var events = await _context.Events
            .Where(e => eventIds.Contains(e.Id) && e.Date >= now)
            .ToDictionaryAsync(e => e.Id);

        var result = new List<FriendSummary>();
        foreach (var friendId in friendIds)
        {
            if (!friends.TryGetValue(friendId, out var friendUser)) continue;

            var upcomingEvents = upcomingReservations
                .Where(r => r.UserId == friendId && events.ContainsKey(r.EventId))
                .Select(r => events[r.EventId])
                .OrderBy(e => e.Date)
                .ToList();

            result.Add(new FriendSummary { Friend = friendUser, UpcomingEvents = upcomingEvents });
        }

        return result.OrderBy(f => f.Friend.Name).ToList();
    }

    public async Task<FriendActionResult> AddFriendAsync(int userId, string emailOrCode)
    {
        emailOrCode = emailOrCode.Trim();
        if (emailOrCode.Length == 0)
        {
            return new FriendActionResult { Success = false, Error = "Enter an email address or friend code." };
        }

        var normalizedEmail = emailOrCode.ToLowerInvariant();
        var target = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail || u.FriendCode == emailOrCode);
        if (target == null)
        {
            return new FriendActionResult { Success = false, Error = "No user found with that email or friend code." };
        }

        if (target.Id == userId)
        {
            return new FriendActionResult { Success = false, Error = "You can't add yourself as a friend." };
        }

        var alreadyFriends = await _context.Friendships.AnyAsync(f => f.UserId == userId && f.FriendUserId == target.Id);
        if (alreadyFriends)
        {
            return new FriendActionResult { Success = false, Error = $"You're already friends with {target.Name}." };
        }

        _context.Friendships.AddRange(
            new Friendship { UserId = userId, FriendUserId = target.Id },
            new Friendship { UserId = target.Id, FriendUserId = userId }
        );
        await _context.SaveChangesAsync();

        return new FriendActionResult { Success = true, Friend = target };
    }
}
