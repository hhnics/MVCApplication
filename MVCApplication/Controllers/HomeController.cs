using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVCApplication.Models;

namespace MVCApplication.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            


            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Jonard()
        {
           
            Collaborators member1 = new Collaborators("Jonard", "Bones", "Roldan", "2025-02569-MN-0", "Antipolo City", "Polytechnic University of the Philippines");

            return View(member1);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
