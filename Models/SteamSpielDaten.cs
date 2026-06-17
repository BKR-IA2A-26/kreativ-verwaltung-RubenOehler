using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace spielbacklog_Oehler_Ruben.Models;

public class SteamApiResponse : Dictionary<string, SteamAppEntry> { }

public class SteamAppEntry
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("data")]
    public SteamAppData? Data { get; set; }
}

public class SteamAppData
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("short_description")]
    public string? ShortDescription { get; set; }

    [JsonPropertyName("header_image")]
    public string? HeaderImage { get; set; }

    [JsonPropertyName("release_date")]
    public SteamReleaseDate? ReleaseDate { get; set; }

    [JsonPropertyName("genres")]
    public List<SteamGenre>? Genres { get; set; }

    [JsonPropertyName("platforms")]
    public SteamPlatforms? Platforms { get; set; }
}

public class SteamReleaseDate
{
    [JsonPropertyName("coming_soon")]
    public bool ComingSoon { get; set; }

    [JsonPropertyName("date")]
    public string? Date { get; set; }
}

public class SteamGenre
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}

public class SteamPlatforms
{
    [JsonPropertyName("windows")]
    public bool Windows { get; set; }

    [JsonPropertyName("mac")]
    public bool Mac { get; set; }

    [JsonPropertyName("linux")]
    public bool Linux { get; set; }
}

public class SteamSpielDaten
{
    public string Titel { get; set; } = string.Empty;
    public string? Beschreibung { get; set; }
    public string? BildUrl { get; set; }
    public short? ReleaseJahr { get; set; }
    public List<string> Genres { get; set; } = new();

    public static SteamSpielDaten AusSteamAppData(SteamAppData data)
    {
        short? jahr = null;
        if (data.ReleaseDate?.Date is string datum)
        {
            var match = Regex.Match(datum, @"\b(\d{4})\b");
            if (match.Success && short.TryParse(match.Groups[1].Value, out var parsed))
                jahr = parsed;
        }

        return new SteamSpielDaten
        {
            Titel = data.Name ?? string.Empty,
            Beschreibung = data.ShortDescription,
            BildUrl = data.HeaderImage,
            ReleaseJahr = jahr,
            Genres = data.Genres?
                .Where(g => g.Description != null)
                .Select(g => g.Description!)
                .ToList() ?? new List<string>()
        };
    }
}
