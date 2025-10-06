namespace WeatherApp.Models;

public sealed class CityWeatherViewModel
{
    public string City { get; set; } = "";
    public string Country { get; set; } = "";
    public WeatherNow? Now { get; set; }
    public List<ForecastItem> Next5Days { get; set; } = new();
    public string? Error { get; set; }
}

