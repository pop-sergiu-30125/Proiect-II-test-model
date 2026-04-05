using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MySQL_testin_purposes.Models;

namespace MySQL_testin_purposes.Controllers
{
    [Route("")]
    [Route("[controller]")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> _logger)
        {
            this._logger = _logger;
        }

        [HttpGet]
        [Route("")]
        [Route("Index")]
        public IActionResult Index()

        {
            return View();
        }

        [Route("Privacy")]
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
