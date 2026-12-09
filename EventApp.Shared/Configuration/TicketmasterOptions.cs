namespace EventApp.Shared.Configuration;

public class TicketmasterOptions
{
    public const string SectionName = "Ticketmaster";

    public string ApiKey { get; set; } = string.Empty;
    public string ApiSecret { get; set; } = string.Empty;

    /// <summary>How often the background job re-syncs events and removes past ones.</summary>
    public double RefreshIntervalHours { get; set; } = 6;
}
