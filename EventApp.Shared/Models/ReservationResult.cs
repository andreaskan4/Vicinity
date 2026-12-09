namespace EventApp.Shared.Models;

public class ReservationResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }
    public Reservation? Reservation { get; set; }
}
