using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainWise.Data;

namespace TrainWise.Controllers
{
    [AllowAnonymous]
    public class CatalogController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CatalogController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Catalog - public course catalog
        public async Task<IActionResult> Index()
        {
            var courses = await _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Instructors)
                .Where(c => c.IsActive)
                .OrderBy(c => c.Title)
                .ToListAsync();

            ViewData["DepartmentCount"] = await _context.Departments.CountAsync();

            return View(courses);
        }

        // GET: Catalog/Details/5 - public course detail page
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var course = await _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Instructors)
                .Include(c => c.Enrollments)
                .Where(c => c.IsActive)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null) return NotFound();

            ViewBag.InstructorCount = course.Instructors.Count;
            ViewData["EnrolledCount"] = course.Enrollments.Count;

            return View(course);
        }

        // GET: Catalog/Instructors - public instructor information
        public async Task<IActionResult> Instructors()
        {
            var instructors = await _context.InstructorProfiles
                .Include(i => i.Courses)
                .OrderBy(i => i.FullName)
                .ToListAsync();

            return View(instructors);
        }

        // GET: Catalog/Live - public Fetch API demo page
        public IActionResult Live()
        {
            return View();
        }
    }
}