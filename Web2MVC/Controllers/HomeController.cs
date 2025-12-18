using Microsoft.AspNetCore.Mvc;

namespace Web2MVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
