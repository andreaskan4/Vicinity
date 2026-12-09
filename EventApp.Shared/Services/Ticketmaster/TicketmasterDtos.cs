using System.Text.Json.Serialization;

namespace EventApp.Shared.Services.Ticketmaster;

public class TicketmasterSearchResponse
{
    [JsonPropertyName("_embedded")]
    public TicketmasterEmbeddedEvents? Embedded { get; set; }
}

public class TicketmasterEmbeddedEvents
{
    [JsonPropertyName("events")]
    public List<TicketmasterEvent> Events { get; set; } = new();
}

public class TicketmasterEvent
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("info")]
    public string? Info { get; set; }

    [JsonPropertyName("pleaseNote")]
    public string? PleaseNote { get; set; }

    [JsonPropertyName("additionalInfo")]
    public string? AdditionalInfo { get; set; }

    [JsonPropertyName("images")]
    public List<TicketmasterImage> Images { get; set; } = new();

    [JsonPropertyName("dates")]
    public TicketmasterDates? Dates { get; set; }

    [JsonPropertyName("classifications")]
    public List<TicketmasterClassification> Classifications { get; set; } = new();

    [JsonPropertyName("_embedded")]
    public TicketmasterEmbeddedVenuesAndAttractions? Embedded { get; set; }
}

public class TicketmasterAttraction
{
    [JsonPropertyName("description")]
    public string? Description { get; set; }
}

public class TicketmasterImage
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("width")]
    public int Width { get; set; }

    [JsonPropertyName("height")]
    public int Height { get; set; }

    /// <summary>e.g. "16_9", "3_2" - Ticketmaster's own crop, as opposed to the raw "_SOURCE" upload.</summary>
    [JsonPropertyName("ratio")]
    public string? Ratio { get; set; }

    /// <summary>True for Ticketmaster's generic placeholder art, which isn't specific to the event.</summary>
    [JsonPropertyName("fallback")]
    public bool Fallback { get; set; }
}

public class TicketmasterDates
{
    [JsonPropertyName("start")]
    public TicketmasterStartDate? Start { get; set; }

    [JsonPropertyName("status")]
    public TicketmasterStatus? Status { get; set; }
}

public class TicketmasterStatus
{
    [JsonPropertyName("code")]
    public string? Code { get; set; }
}

public class TicketmasterStartDate
{
    [JsonPropertyName("localDate")]
    public string? LocalDate { get; set; }

    [JsonPropertyName("localTime")]
    public string? LocalTime { get; set; }

    [JsonPropertyName("dateTime")]
    public DateTime? DateTime { get; set; }
}

public class TicketmasterClassification
{
    [JsonPropertyName("segment")]
    public TicketmasterNamedRef? Segment { get; set; }
}

public class TicketmasterNamedRef
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }
}

public class TicketmasterEmbeddedVenuesAndAttractions
{
    [JsonPropertyName("venues")]
    public List<TicketmasterVenue> Venues { get; set; } = new();

    [JsonPropertyName("attractions")]
    public List<TicketmasterAttraction> Attractions { get; set; } = new();
}

public class TicketmasterVenue
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("city")]
    public TicketmasterNamedRef? City { get; set; }

    [JsonPropertyName("state")]
    public TicketmasterStateRef? State { get; set; }

    [JsonPropertyName("location")]
    public TicketmasterLocation? Location { get; set; }
}

public class TicketmasterStateRef
{
    [JsonPropertyName("stateCode")]
    public string? StateCode { get; set; }
}

public class TicketmasterLocation
{
    [JsonPropertyName("latitude")]
    public string? Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public string? Longitude { get; set; }
}
