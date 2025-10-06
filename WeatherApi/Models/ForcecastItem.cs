namespace WeatherApp.Models;

public sealed class ForecastItem
{
    public DateTime TimeUtc { get; set; }
    public double TempC { get; set; }
    public string Icon { get; set; } = "";
    public string Description { get; set; } = "";
}
