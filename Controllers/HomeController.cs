using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainWise.Models;
using System.Diagnostics;

namespace TrainWise.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            if (User.IsInRole("Administrator"))
                return RedirectToAction("Index", "Departments");

            if (User.IsInRole("Instructor"))
                return RedirectToAction("MyCourses", "Instructor");

            if (User.IsInRole("Student"))
                return RedirectToAction("MyCourses", "Student");

            return RedirectToAction("Index", "Catalog");
        }

        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

        [AllowAnonymous]
        public IActionResult StatusCode(int code)
        {
            ViewData["Code"] = code;
            return View();
        }
    }
}