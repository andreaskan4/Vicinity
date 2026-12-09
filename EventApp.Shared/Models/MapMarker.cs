namespace EventApp.Shared.Models;

/// <summary>A single pin to plot on an EventMap component; not a persisted entity.</summary>
public class MapMarker
{
    public double Lat { get; set; }
    public double Lng { get; set; }
    public string Color { get; set; } = "#4f46e5";
    public string Popup { get; set; } = "";
}
