namespace EventApp.Shared.Models;

public class FriendActionResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }
    public User? Friend { get; set; }
}
