using System;
using MakeMyFika.Web.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace MakeMyFika.Web.Controllers;

public class PastriesController : Controller
{

private IPastryRepository _pastryRepository;
    public PastriesController(IPastryRepository pastryRepository)
    {
        _pastryRepository = pastryRepository;
    }

    public IActionResult Index()
    {
        return View(_pastryRepository.GetAll());
    }

}
