using Microsoft.AspNetCore.Mvc;

namespace ConsultorioDental.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}