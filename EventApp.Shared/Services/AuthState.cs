using EventApp.Shared.Models;

namespace EventApp.Shared.Services;

public class AuthState
{
    public User? CurrentUser { get; set; }
    public bool IsLoggedIn => CurrentUser != null;
    
    public event Action? OnChange;
    
    public void NotifyStateChanged() => OnChange?.Invoke();
}
