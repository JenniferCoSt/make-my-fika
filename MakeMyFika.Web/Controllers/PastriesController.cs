using System;
using Microsoft.AspNetCore.Mvc;

namespace MakeMyFika.Web.Controllers;

public class PastriesController : Controller
{

    public IActionResult Index()
    {
        return View();
    }

}
