using Microsoft.AspNetCore.Mvc;

namespace RtcWebApi.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "RTC Web API - Welcome";
            return View();
        }
    }
}


