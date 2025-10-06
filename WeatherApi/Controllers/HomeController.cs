using Microsoft.AspNetCore.Mvc;

namespace WeatherApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();          // Home Page
    public IActionResult About() => View();          // About Us Page

    // Error & status pages
    public IActionResult Error(string? message = null)
    {
        ViewBag.Message = message ?? "There was an unexpected problem.";
        return View();
    }

    public IActionResult Status(int code)
    {
        ViewBag.Code = code;
        return View();
    }
}
