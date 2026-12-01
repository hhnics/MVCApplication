using Microsoft.AspNetCore.Mvc;

namespace MVCApplication.Controllers
{
    public class HanahController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}