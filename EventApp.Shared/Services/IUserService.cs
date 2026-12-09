using EventApp.Shared.Models;

namespace EventApp.Shared.Services;

public interface IUserService
{
    Task<User?> LoginAsync(string email, string password);
    Task<RegisterResult> RegisterAsync(string name, string email, string password);
    Task<User?> GetUserAsync(int id);
    Task<bool> UpdateUserAsync(User user);
    Task LogoutAsync();
}
