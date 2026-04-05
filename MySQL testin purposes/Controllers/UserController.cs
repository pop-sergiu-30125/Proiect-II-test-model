using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySQL_testin_purposes.Models;
using MySQL_testin_purposes.Services;
using System.Threading.Tasks;

namespace MySQL_testin_purposes.Controllers
{
    [Route("User")]
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        private readonly IFacultyService _facultyService;

        public UserController(IUserService userService, IFacultyService facultyService)
        {
            _userService = userService;
            _facultyService = facultyService;
        }

        [Route("")]
        [Route("Index")]
        public async Task<IActionResult> Index(string searchTerm)
        {
            IEnumerable<User> users;
            if (!string.IsNullOrEmpty(searchTerm))
            {
                users = await _userService.SearchUsersAsync(searchTerm);
            }
            else
            {
                users = await _userService.GetAllUsersAsync();
            }
            ViewData["CurrentFilter"] = searchTerm;
            return View(users);
        }

        [HttpGet]
        [Route("Create")]
        public async Task<IActionResult> Create()
        {

            var faculties = await _facultyService.GetAllFacultiesAsync();
            ViewBag.Faculties = new SelectList(faculties, "Id", "Name");
            return View();
        }

        [HttpPost]
        [Route("Create")]
        public async Task<IActionResult> Create(User user)

        {
            if (ModelState.IsValid)
            {
                await _userService.CreateUserAsync(user);
                return RedirectToAction(nameof(Index));
            }
            
            var faculties = await _facultyService.GetAllFacultiesAsync();
            ViewBag.Faculties = new SelectList(faculties, "Id", "Name", user.FacultyId);
            return View(user);
        }
    }
}
