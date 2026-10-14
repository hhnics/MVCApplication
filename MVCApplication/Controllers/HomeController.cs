using System.Diagnostics;
using Microsoft.AspNetCore.Identity;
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
        public IActionResult Profile()
        {
            Profile Raphael = new Profile
            {
                FirstName = "Raphael Joachim",
                MiddleName = "Gonzales",
                LastName = "Alafriz",
                SchoolName = "Polytechnic University of the Philippines",
                Birthday = "October 26, 2005",
                Address = "Taguig City",
                Occupation = "Student"
            };
            return View(Raphael);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
