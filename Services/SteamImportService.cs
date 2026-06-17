using System.Text.Json;
using System.Text.RegularExpressions;
using spielbacklog_Oehler_Ruben.Models;

namespace spielbacklog_Oehler_Ruben.Services;

public class SteamImportService
{
    private readonly HttpClient _httpClient;

    public SteamImportService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<SteamSpielDaten?> LadeSpieldatenAsync(string steamUrl)
    {
        var appId = ExtrahiereAppId(steamUrl);
        if (appId is null)
            return null;

        try
        {
            var url = $"https://store.steampowered.com/api/appdetails?appids={appId}&l=german";
            var response = await _httpClient.GetStringAsync(url);

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var apiResponse = JsonSerializer.Deserialize<SteamApiResponse>(response, options);

            if (apiResponse is null)
                return null;

            var key = appId.ToString();
            if (!apiResponse.TryGetValue(key, out var entry) || !entry.Success || entry.Data is null)
                return null;

            return SteamSpielDaten.AusSteamAppData(entry.Data);
        }
        catch
        {
            return null;
        }
    }

    private static ulong? ExtrahiereAppId(string steamUrl)
    {
        if (string.IsNullOrWhiteSpace(steamUrl))
            return null;

        var match = Regex.Match(steamUrl, @"store\.steampowered\.com/app/(\d+)");
        if (match.Success && ulong.TryParse(match.Groups[1].Value, out var id))
            return id;

        if (ulong.TryParse(steamUrl.Trim(), out var directId))
            return directId;

        return null;
    }
}
