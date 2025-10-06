namespace WeatherApp.Models;

public sealed class DashboardViewModel
{
    public List<CityWeatherViewModel> Cities { get; set; } = new();
}
