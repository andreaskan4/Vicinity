using System.Net.Http.Json;
using EventApp.Shared.Models;
using EventApp.Shared.Services;

namespace EventApp.Shared.Services;

public class ClientUserService : IUserService
{
    private readonly HttpClient _httpClient;

    public ClientUserService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<User?> LoginAsync(string email, string password)
    {
        var response = await _httpClient.PostAsJsonAsync("api/users/login", new User { Email = email, PasswordHash = password });
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<User>();
        }
        return null;
    }

    public async Task<RegisterResult> RegisterAsync(string name, string email, string password)
    {
        var response = await _httpClient.PostAsJsonAsync("api/users/register", new { name, email, password });
        return await response.Content.ReadFromJsonAsync<RegisterResult>()
               ?? new RegisterResult { Success = false, Error = "Unexpected error." };
    }

    public async Task<User?> GetUserAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<User>($"api/users/{id}");
    }

    public async Task<bool> UpdateUserAsync(User user)
    {
        var response = await _httpClient.PutAsJsonAsync("api/users", user);
        return response.IsSuccessStatusCode;
    }

    public Task LogoutAsync()
    {
        return Task.CompletedTask;
    }
}
