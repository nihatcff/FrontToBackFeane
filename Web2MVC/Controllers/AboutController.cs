using Microsoft.AspNetCore.Mvc;

namespace Web2MVC.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
