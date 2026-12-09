using EventApp.Shared.Models;
using EventApp.Shared.Services;
using EventApp.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace EventApp.Shared.Services;

public class ServerFavoriteService : IFavoriteService
{
    private readonly AppDbContext _context;

    public ServerFavoriteService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<int>> GetMyFavoriteEventIdsAsync(int userId)
    {
        return await _context.Favorites.Where(f => f.UserId == userId).Select(f => f.EventId).ToListAsync();
    }

    public async Task<bool> ToggleFavoriteAsync(int userId, int eventId)
    {
        var existing = await _context.Favorites.FirstOrDefaultAsync(f => f.UserId == userId && f.EventId == eventId);
        if (existing != null)
        {
            _context.Favorites.Remove(existing);
            await _context.SaveChangesAsync();
            return false;
        }

        _context.Favorites.Add(new Favorite { UserId = userId, EventId = eventId });
        await _context.SaveChangesAsync();
        return true;
    }
}
