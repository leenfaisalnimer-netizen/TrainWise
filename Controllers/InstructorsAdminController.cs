using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainWise.Data;
using TrainWise.Models;
using TrainWise.Models.ViewModels;

namespace TrainWise.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class InstructorsAdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public InstructorsAdminController(ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: list all instructors
        public async Task<IActionResult> Index()
        {
            var instructors = await _context.InstructorProfiles
                .Include(i => i.ApplicationUser)
                .Include(i => i.Courses)
                .ToListAsync();
            return View(instructors);
        }

        // GET: create instructor form
        public IActionResult Create() => View();

        // POST: create the user, assign Instructor role, create the one-to-one profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateInstructorViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // 1. Create the Identity user
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
            }

            // 2. Assign the Instructor role
            await _userManager.AddToRoleAsync(user, "Instructor");

            // 3. Create the one-to-one InstructorProfile
            _context.InstructorProfiles.Add(new InstructorProfile
            {
                ApplicationUserId = user.Id,
                FullName = model.FullName,
                Specialization = model.Specialization
            });
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: assign instructors to a course (shadow join many-to-many)
        public async Task<IActionResult> Assign(int? courseId)
        {
            if (courseId == null) return NotFound();

            var course = await _context.Courses
                .Include(c => c.Instructors)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null) return NotFound();

            var allInstructors = await _context.InstructorProfiles.ToListAsync();
            var assignedIds = course.Instructors.Select(i => i.Id).ToHashSet();

            var vm = new AssignInstructorsViewModel
            {
                CourseId = course.Id,
                CourseTitle = course.Title,
                Instructors = allInstructors.Select(i => new InstructorCheckbox
                {
                    InstructorProfileId = i.Id,
                    FullName = i.FullName,
                    IsAssigned = assignedIds.Contains(i.Id)
                }).ToList()
            };

            return View(vm);
        }

        // POST: save the instructor assignments
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Assign(AssignInstructorsViewModel model)
        {
            var course = await _context.Courses
                .Include(c => c.Instructors)
                .FirstOrDefaultAsync(c => c.Id == model.CourseId);

            if (course == null) return NotFound();

            var selectedIds = model.Instructors
                .Where(i => i.IsAssigned)
                .Select(i => i.InstructorProfileId)
                .ToHashSet();

            course.Instructors.Clear();
            var selected = await _context.InstructorProfiles
                .Where(i => selectedIds.Contains(i.Id))
                .ToListAsync();

            foreach (var instructor in selected)
                course.Instructors.Add(instructor);

            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Courses");
        }
    }
}