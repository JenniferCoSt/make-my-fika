using MakeMyFika.Web.DTOs;
using MakeMyFika.Web.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace MakeMyFika.Web.Controllers;

public class PastriesController : Controller
{

    private readonly IPastryRepository _pastryRepository;
    public PastriesController(IPastryRepository pastryRepository)
    {
        _pastryRepository = pastryRepository;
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
}
