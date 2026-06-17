using System.Text.Json;
using System.Text.Json.Serialization;

namespace spielbacklog_Oehler_Ruben.Services;

public class SteamBibliothekSpiel
{
    public ulong AppId { get; set; }
    public string Name { get; set; } = string.Empty;
    public long RtimeLastPlayed { get; set; }
    public int PlaytimeForever { get; set; }
}

public class SteamBibliothekService
{
    private readonly HttpClient _httpClient;

    public SteamBibliothekService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<SteamBibliothekSpiel>> LadeBibliothekAsync(string steamId, string apiKey)
    {
        try
        {
            var url = $"https://api.steampowered.com/IPlayerService/GetOwnedGames/v1/?key={apiKey}&steamid={steamId}&include_appinfo=true&include_played_free_games=true";
            var response = await _httpClient.GetStringAsync(url);

            if (string.IsNullOrWhiteSpace(response))
                return [];

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var apiResponse = JsonSerializer.Deserialize<SteamBibliothekResponse>(response, options);

            if (apiResponse?.Response?.Games is null)
                return [];

            return apiResponse.Response.Games
                .Select(g => new SteamBibliothekSpiel
                {
                    AppId = g.Appid,
                    Name = g.Name,
                    RtimeLastPlayed = g.RtimeLastPlayed,
                    PlaytimeForever = g.PlaytimeForever
                })
                .ToList();
        }
        catch
        {
            return [];
        }
    }
}

internal class SteamBibliothekResponse
{
    [JsonPropertyName("response")]
    public SteamBibliothekResponseInner? Response { get; set; }
}

internal class SteamBibliothekResponseInner
{
    [JsonPropertyName("game_count")]
    public int GameCount { get; set; }

    [JsonPropertyName("games")]
    public List<SteamBibliothekSpielRaw>? Games { get; set; }
}

internal class SteamBibliothekSpielRaw
{
    [JsonPropertyName("appid")]
    public ulong Appid { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("playtime_forever")]
    public int PlaytimeForever { get; set; }

    [JsonPropertyName("rtime_last_played")]
    public long RtimeLastPlayed { get; set; }
}
