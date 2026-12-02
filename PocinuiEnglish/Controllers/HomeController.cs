using Microsoft.AspNetCore.Mvc;

namespace PocinuiEnglish.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
