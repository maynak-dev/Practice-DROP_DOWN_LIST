using System.Diagnostics;
using DROP_DOWN_LIST.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DROP_DOWN_LIST.Controllers
{
    public enum Gender  //MVC5 Approach
    {
        Male = 0,
        Female = 1
    }
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            List<SelectListItem> genderList = new()
            {
                new SelectListItem {Value = "Male", Text = "Male"},
                new SelectListItem {Value = "Female", Text = "Female"}
            };
            ViewBag.Gender = genderList;
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
