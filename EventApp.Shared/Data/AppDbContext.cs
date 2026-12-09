using EventApp.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace EventApp.Shared.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Event> Events { get; set; } = null!;
    public DbSet<Reservation> Reservations { get; set; } = null!;
    public DbSet<Favorite> Favorites { get; set; } = null!;
    public DbSet<Friendship> Friendships { get; set; } = null!;
    public DbSet<EventInvitation> Invitations { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>().HasIndex(u => u.FriendCode).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<Friendship>().HasIndex(f => new { f.UserId, f.FriendUserId }).IsUnique();
        modelBuilder.Entity<Event>().HasIndex(e => e.ExternalId).IsUnique();
        modelBuilder.Entity<Event>().HasIndex(e => e.Date);

        // Seed some initial data - demo login is test@example.com / Demo1234!
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Email = "test@example.com", PasswordHash = "skjTJWpepgLJ2VOYV/NY5w==.2sfUr5Kv8HR3fWA16ApYS6YIeom8uh3Os1wvBzCJNaM=", Name = "Test User", DarkModeEnabled = false, NotificationsEnabled = true, FriendCode = "10000001" }
        );

        // Events are no longer seeded here - they're populated at startup from the
        // Ticketmaster Discovery API by TicketmasterEventSyncService. Favorites/Reservations
        // for the demo account are seeded at runtime too (see Program.cs / MauiProgram.cs),
        // once real event ids exist to point at.
    }
}
