using Microsoft.AspNetCore.Mvc;

namespace MVCintro.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<string> names = new List<string>()
            {
                "Elnur",
                "Terlan",
                "Amin",
                "Fexri"
            };


            return View(names);
        }
    }
}
