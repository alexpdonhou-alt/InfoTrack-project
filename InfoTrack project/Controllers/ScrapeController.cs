using Microsoft.AspNetCore.Mvc;

namespace InfoTrack_project.Controllers
{
    public class ScrapeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
