using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Models;
using StudentManagementSystem.Models.ViewModels;
using StudentManagementSystem.Services;

namespace StudentManagementSystem.Controllers
{
    public class StudentsController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: /Students
        public async Task<IActionResult> Index(string search)
        {
            IEnumerable<Student> students;

            if (!string.IsNullOrWhiteSpace(search))
            {
                students = await _studentService.SearchByNameAsync(search);
            }
            else
            {
                students = await _studentService.GetStudentsOlderThanAsync(18);
            }

            int totalCount = await _studentService.GetCountAsync();

            int adultCount;
            List<Student> temp = new List<Student>(students);
            adultCount = temp.Count;

            StudentListViewModel vm = new StudentListViewModel
            {
                Students = temp,
                TotalCount = totalCount,
                AdultCount = adultCount,
                Search = search
            };

            return View(vm);
        }

        // GET: /Students/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (!ModelState.IsValid)
            {
                return View(student);
            }

            await _studentService.AddStudentAsync(student);
            return RedirectToAction(nameof(Index));
        }
    }
}
