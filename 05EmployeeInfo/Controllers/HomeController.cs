using _05EmployeeInfo.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace _05EmployeeInfo.Controllers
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
    }
}
