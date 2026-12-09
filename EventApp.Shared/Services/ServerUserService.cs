using EventApp.Shared.Models;
using EventApp.Shared.Services;
using EventApp.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace EventApp.Shared.Services;

public class ServerUserService : IUserService
{
    private readonly AppDbContext _context;

    public ServerUserService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> LoginAsync(string email, string password)
    {
        // SQLite's default `=` comparison is case-sensitive, so without normalizing, a user who
        // registered as "Jane@Example.com" couldn't log back in as "jane@example.com".
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);
        return user != null && PasswordHasher.Verify(password, user.PasswordHash) ? user : null;
    }

    public async Task<RegisterResult> RegisterAsync(string name, string email, string password)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        var emailTaken = await _context.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail);
        if (emailTaken)
        {
            return new RegisterResult { Success = false, Error = "An account with this email already exists." };
        }

        var user = new User
        {
            Name = name,
            Email = normalizedEmail,
            PasswordHash = PasswordHasher.Hash(password),
            DarkModeEnabled = false,
            NotificationsEnabled = true,
            FriendCode = await GenerateUniqueFriendCodeAsync()
        };

        _context.Users.Add(user);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // The email/friend-code checks above are check-then-insert, not transactionally
            // isolated, so two concurrent registrations can both pass them and only fail here
            // against the unique indexes. Rare, but must not surface as an unhandled 500.
            _context.Entry(user).State = EntityState.Detached;
            return new RegisterResult { Success = false, Error = "Could not create your account - please try again." };
        }

        return new RegisterResult { Success = true, User = user };
    }

    private async Task<string> GenerateUniqueFriendCodeAsync()
    {
        for (var attempt = 0; attempt < 20; attempt++)
        {
            var code = Random.Shared.Next(0, 100_000_000).ToString("D8");
            if (!await _context.Users.AnyAsync(u => u.FriendCode == code))
            {
                return code;
            }
        }

        throw new InvalidOperationException("Could not generate a unique friend code.");
    }

    public async Task<User?> GetUserAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<bool> UpdateUserAsync(User user)
    {
        var existing = await _context.Users.FindAsync(user.Id);
        if (existing == null) return false;

        existing.Name = user.Name;
        existing.DarkModeEnabled = user.DarkModeEnabled;
        existing.NotificationsEnabled = user.NotificationsEnabled;
        existing.AvatarUrl = user.AvatarUrl;
        existing.Language = user.Language;
        existing.DistanceUnit = user.DistanceUnit;
        existing.SearchRadiusMiles = user.SearchRadiusMiles;

        await _context.SaveChangesAsync();
        return true;
    }

    public Task LogoutAsync()
    {
        // Server side logout logic (e.g. invalidate cookie) could go here
        return Task.CompletedTask;
    }
}
