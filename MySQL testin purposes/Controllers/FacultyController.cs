using Microsoft.AspNetCore.Mvc;
using MySQL_testin_purposes.Models;
using MySQL_testin_purposes.Services;
using System.Threading.Tasks;

namespace MySQL_testin_purposes.Controllers
{
    [Route("Faculty")]
    public class FacultyController : Controller
    {
        private readonly IFacultyService _service;

        public FacultyController(IFacultyService service)
        {
            _service = service;
        }

        [Route("")]
        [Route("Index")]
        public async Task<IActionResult> Index()
        {
            var faculties = await _service.GetAllFacultiesAsync();
            return View(faculties);
        }

        [Route("Create")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Route("Create")]
        public async Task<IActionResult> Create(Faculty faculty)

        {
            if (ModelState.IsValid)
            {
                await _service.CreateFacultyAsync(faculty);
                return RedirectToAction(nameof(Index));
            }
            return View(faculty);
        }
    }
}
