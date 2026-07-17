using Microsoft.AspNetCore.Mvc;

namespace ZelburySimulator.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
    
}