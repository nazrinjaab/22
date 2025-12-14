using Microsoft.AspNetCore.Mvc;

namespace MiniProjectMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
