using System.Net;
using System.Text.Json;
using WeatherApp.Models;

namespace WeatherApp.Services;

public sealed class WeatherApiClient(HttpClient http, IConfiguration cfg, ILogger<WeatherApiClient> logger)
{
    private readonly HttpClient _http = http;
    private readonly ILogger _log = logger;
    private readonly string _apiKey = cfg["OpenWeather:ApiKey"] ?? "";
    private readonly string _units = cfg["OpenWeather:Units"] ?? "metric";
    private readonly string _lang = cfg["OpenWeather:Lang"] ?? "en";

    private void EnsureApiKey()
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
            throw new InvalidOperationException("API key is missing. Please set it in User Secret.");
    }

    public async Task<WeatherNow> GetCurrentAsync(string city, CancellationToken ct = default)
    {
        EnsureApiKey();
        var url = $"data/2.5/weather?q={Uri.EscapeDataString(city)}&appid={_apiKey}&units={_units}&lang={_lang}";
        using var res = await _http.GetAsync(url, ct);

        if (res.StatusCode == HttpStatusCode.Unauthorized)
            throw new ApplicationException("Invalid API key (401).");
        if (res.StatusCode == HttpStatusCode.NotFound)
            throw new ApplicationException($"City '{city}' not found (404).");
        if (!res.IsSuccessStatusCode)
            throw new ApplicationException($"Error API ({(int)res.StatusCode}).");

        using var stream = await res.Content.ReadAsStreamAsync(ct);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
        var root = doc.RootElement;

        return new WeatherNow
        {
            City = root.GetProperty("name").GetString() ?? city,
            Country = root.GetProperty("sys").GetProperty("country").GetString() ?? "",
            TempC = root.GetProperty("main").GetProperty("temp").GetDouble(),
            FeelsLikeC = root.GetProperty("main").GetProperty("feels_like").GetDouble(),
            Humidity = root.GetProperty("main").GetProperty("humidity").GetInt32(),
            WindMs = root.TryGetProperty("wind", out var w) && w.TryGetProperty("speed", out var s) ? s.GetDouble() : 0,
            Description = root.GetProperty("weather")[0].GetProperty("description").GetString() ?? "",
            Icon = root.GetProperty("weather")[0].GetProperty("icon").GetString() ?? "01d",
            TimestampUtc = DateTime.UtcNow
        };
    }

    public async Task<List<ForecastItem>> GetForecastAsync(string city, CancellationToken ct = default)
    {
        EnsureApiKey();
        var url = $"data/2.5/forecast?q={Uri.EscapeDataString(city)}&appid={_apiKey}&units={_units}&lang={_lang}";
        using var res = await _http.GetAsync(url, ct);

        if (res.StatusCode == HttpStatusCode.Unauthorized)
            throw new ApplicationException("Invalid API key (401).");
        if (res.StatusCode == HttpStatusCode.NotFound)
            throw new ApplicationException($"City '{city}' not found (404).");
        if (!res.IsSuccessStatusCode)
            throw new ApplicationException($"Error API ({(int)res.StatusCode}).");

        using var stream = await res.Content.ReadAsStreamAsync(ct);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

        if (!doc.RootElement.TryGetProperty("list", out var list))
            throw new ApplicationException("The API response format was unexpected.");

        var items = new List<ForecastItem>();
        foreach (var item in list.EnumerateArray())
        {
            items.Add(new ForecastItem
            {
                TimeUtc = DateTimeOffset.FromUnixTimeSeconds(item.GetProperty("dt").GetInt64()).UtcDateTime,
                TempC = item.GetProperty("main").GetProperty("temp").GetDouble(),
                Icon = item.GetProperty("weather")[0].GetProperty("icon").GetString() ?? "01d",
                Description = item.GetProperty("weather")[0].GetProperty("description").GetString() ?? ""
            });
        }

        
        return items
            .GroupBy(i => i.TimeUtc.Date)
            .Select(g => g.OrderBy(x => Math.Abs((x.TimeUtc - g.Key.AddHours(12)).TotalHours)).First())
            .Take(5)
            .ToList();
    }
}
