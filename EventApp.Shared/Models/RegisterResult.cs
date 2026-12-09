namespace EventApp.Shared.Models;

public class RegisterResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }
    public User? User { get; set; }
}
