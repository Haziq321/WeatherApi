using Microsoft.AspNetCore.Mvc;
using WeatherApp.Models;
using WeatherApp.Services;

namespace WeatherApp.Controllers;

public class DashboardController(WeatherApiClient api) : Controller
{
    [HttpGet]
    public IActionResult Index() => View(new DashboardViewModel());

    // Ajax endpoint: render kad bandar (multi-city)
    [HttpPost]
    public async Task<IActionResult> CityCards([FromBody] List<string> cities, CancellationToken ct)
    {
        var vms = new List<CityWeatherViewModel>();
        foreach (var city in cities.Distinct().Where(c => !string.IsNullOrWhiteSpace(c)))
        {
            try
            {
                var now = await api.GetCurrentAsync(city, ct);
                var fc = await api.GetForecastAsync(city, ct);
                vms.Add(new CityWeatherViewModel
                {
                    City = now.City,
                    Country = now.Country,
                    Now = now,
                    Next5Days = fc
                });
            }
            catch (Exception ex)
            {
                vms.Add(new CityWeatherViewModel { City = city, Error = ex.Message });
            }
        }
        return PartialView("~/Views/Shared/Partials/_CityCards.cshtml", vms);
    }

    // Optional: page details for one city (input-based flow)
    [HttpGet]
    public async Task<IActionResult> Details(string q, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            ViewBag.Error = "Please insert City Name: ";
            return View();
        }
        try
        {
            var now = await api.GetCurrentAsync(q, ct);
            var fc = await api.GetForecastAsync(q, ct);
            return View(new CityWeatherViewModel { City = now.City, Country = now.Country, Now = now, Next5Days = fc });
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            return View();
        }
    }
}
