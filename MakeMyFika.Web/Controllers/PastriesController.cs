using MakeMyFika.Web.Clients;
using MakeMyFika.Web.DTOs;
using MakeMyFika.Web.Repositories;
using MakeMyFika.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MakeMyFika.Web.Controllers;

public class PastriesController : Controller
{

    private readonly IPastryRepository _pastryRepository;

    private readonly WeatherClient _weatherClient;

    public PastriesController(IPastryRepository pastryRepository, WeatherClient weatherClient)
    {
        _pastryRepository = pastryRepository;
        _weatherClient = weatherClient;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(_pastryRepository.GetAll());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(PastryRequestDto pastryRequest)
    {
        if (!ModelState.IsValid) return View(pastryRequest);

        _pastryRepository.Create(PastryMapper.ToPastry(pastryRequest));

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(string id)
    {
        var pastry = _pastryRepository.GetById(id);
        if (pastry == null) return NotFound();
        var weather = await _weatherClient.GetWeatherAsync();
        ViewBag.Recommendation = RecommendationService.GetRecommendation(weather?.Current, pastry.Topping);

        return View(pastry);
    }
}
