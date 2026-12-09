namespace EventApp.Shared.Models;

public class InvitationResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }
    public EventInvitation? Invitation { get; set; }
}
