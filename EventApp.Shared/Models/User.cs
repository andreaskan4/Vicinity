namespace EventApp.Shared.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool DarkModeEnabled { get; set; } = true;
    public bool NotificationsEnabled { get; set; } = true;

    /// <summary>8-digit code other users can enter to add this user as a friend.</summary>
    public string FriendCode { get; set; } = string.Empty;

    /// <summary>A data: URL for the user's chosen profile picture, or null to fall back to their initial.</summary>
    public string? AvatarUrl { get; set; }

    /// <summary>ISO 639-1 UI language code (e.g. "en", "el"). See Localization/Translations.cs for supported codes.</summary>
    public string Language { get; set; } = "en";

    /// <summary>Display unit for distances - "mi" or "km". Storage stays in miles regardless.</summary>
    public string DistanceUnit { get; set; } = "km";

    /// <summary>How far from the user's location events are shown, stored in miles regardless of DistanceUnit. Defaults to a round 50km.</summary>
    public double SearchRadiusMiles { get; set; } = 50 / 1.60934;
}
