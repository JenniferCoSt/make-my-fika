using MakeMyFika.Web.Clients;
using MakeMyFika.Web.DTOs;
using MakeMyFika.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MakeMyFika.Web.Controllers;

public class PastriesController : Controller
{

    private readonly IPastryService _pastryService;

    private readonly WeatherClient _weatherClient;

    public PastriesController(IPastryService pastryService, WeatherClient weatherClient)
    {
        _pastryService = pastryService;
        _weatherClient = weatherClient;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        return View(await _pastryService.GetAllAsync());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(PastryRequestDto pastryRequest)
    {
        if (!ModelState.IsValid) return View(pastryRequest);

        await _pastryService.CreateAsync(pastryRequest);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var pastry = await _pastryService.GetByIdAsync(id);
        if (pastry == null) return NotFound();
        var weather = await _weatherClient.GetWeatherAsync();
        ViewBag.Recommendation = RecommendationService.GetRecommendation(weather?.Current, pastry.Topping);

        return View(pastry);
    }
}
