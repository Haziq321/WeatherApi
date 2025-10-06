namespace WeatherApp.Models;

public sealed class WeatherNow
{
    public string City { get; set; } = "";
    public string Country { get; set; } = "";
    public double TempC { get; set; }
    public string Description { get; set; } = "";
    public string Icon { get; set; } = "01d";
    public double FeelsLikeC { get; set; }
    public int Humidity { get; set; }
    public double WindMs { get; set; }
    public DateTime TimestampUtc { get; set; }
}
