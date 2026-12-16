using Microsoft.AspNetCore.Mvc;

namespace MyMVCMovieApp.Controllers;

public class MyMVCController : Controller
{
    public IActionResult Welcome(string name = "Cenika", int numTimes = 1)
    {
        ViewBag.Message = "Hello " + name;
        ViewBag.NumTimes = numTimes;
        return View();
    }
}
